using System;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Ghostlist.Windows;

namespace Ghostlist;

public sealed class Plugin : IDalamudPlugin
{
    private const string Command = "/ghostlist";

    private readonly IDalamudPluginInterface pi;
    private readonly ICommandManager commands;
    private readonly IFramework framework;
    private readonly IClientState clientState;
    private readonly Configuration config;
    private readonly FriendTracker tracker;
    private readonly WindowSystem windows = new("Ghostlist");
    private readonly MainWindow main;
    private DateTime nextPoll = DateTime.MinValue;
    private DateTime nextSave = DateTime.MinValue;
    private bool dirty;

    public Plugin(
        IDalamudPluginInterface pi,
        ICommandManager commands,
        IFramework framework,
        IClientState clientState,
        IDataManager data,
        IPluginLog log)
    {
        this.pi = pi;
        this.commands = commands;
        this.framework = framework;
        this.clientState = clientState;

        config = pi.GetPluginConfig() as Configuration ?? new Configuration();
        Loc.Current = config.Language;
        var source = new GameFriendSource(data, log);
        tracker = new FriendTracker(config, source);
        main = new MainWindow(config, tracker, source, () => pi.SavePluginConfig(config));
        windows.AddWindow(main);

        commands.AddHandler(Command, new CommandInfo((_, _) => main.Toggle())
        {
            HelpMessage = "Open Ghostlist (friend list inactivity viewer)."
        });

        pi.UiBuilder.Draw += windows.Draw;
        pi.UiBuilder.OpenMainUi += main.Toggle;
        framework.Update += OnUpdate;
    }

    private void OnUpdate(IFramework _)
    {
        if (!clientState.IsLoggedIn) return;
        var now = DateTime.UtcNow;

        if (now >= nextPoll)
        {
            nextPoll = now.AddSeconds(10);
            dirty |= tracker.Poll();
        }

        if (dirty && now >= nextSave)
        {
            nextSave = now.AddMinutes(1);
            dirty = false;
            pi.SavePluginConfig(config);
        }
    }

    public void Dispose()
    {
        framework.Update -= OnUpdate;
        pi.UiBuilder.Draw -= windows.Draw;
        pi.UiBuilder.OpenMainUi -= main.Toggle;
        commands.RemoveHandler(Command);
        windows.RemoveAllWindows();
        pi.SavePluginConfig(config);
    }
}
