using System;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui; // older API levels: using ImGuiNET;
using Dalamud.Interface.Windowing;

namespace Ghostlist.Windows;

public sealed class MainWindow : Window
{
    private readonly Configuration config;
    private readonly FriendTracker tracker;
    private readonly GameFriendSource source;
    private readonly Action saveConfig;

    private string search = string.Empty;
    private int minDays = 0;
    private bool hideNoData = false;
    private FriendEntry? pending;
    private bool openConfirm;
    private string status = string.Empty;

    public MainWindow(Configuration config, FriendTracker tracker, GameFriendSource source, Action saveConfig)
        : base("Ghostlist###GhostlistMain", ImGuiWindowFlags.None)
    {
        this.config = config;
        this.tracker = tracker;
        this.source = source;
        this.saveConfig = saveConfig;
        Size = new Vector2(660, 430);
        SizeCondition = ImGuiCond.FirstUseEver;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(500, 280),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue),
        };
    }

    public override void PreDraw()
    {
        ImGui.PushStyleColor(ImGuiCol.TitleBg, Theme.Void);
        ImGui.PushStyleColor(ImGuiCol.TitleBgActive, Theme.Midnight);
    }

    public override void PostDraw() => ImGui.PopStyleColor(2);

    public override void Draw()
    {
        if (!ImGui.BeginTabBar("##tabs")) return;

        // "###id" keeps the tab stable when its translated label changes.
        if (ImGui.BeginTabItem($"{Loc.T("tab.friends")}###tabFriends"))
        {
            DrawFriends();
            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem($"{Loc.T("tab.language")}###tabLanguage"))
        {
            DrawLanguage();
            ImGui.EndTabItem();
        }

        ImGui.EndTabBar();
    }

    // ---------------------------------------------------------------- language tab

    private void DrawLanguage()
    {
        ImGui.Spacing();
        ImGui.TextColored(Theme.Violet, Loc.T("lang.label"));
        ImGui.Spacing();

        foreach (var (id, native) in Loc.Languages)
        {
            if (ImGui.RadioButton(native, Loc.Current == id))
            {
                Loc.Current = id;
                config.Language = id;
                saveConfig();
            }
        }

        ImGui.Spacing();
        ImGui.TextDisabled(Loc.T("lang.note"));
    }

    // ---------------------------------------------------------------- friends tab

    private void DrawFriends()
    {
        var friends = tracker.Friends;
        var offline = friends.Count(f => !f.IsOnline);
        ImGui.TextColored(Theme.Violet, Loc.T("friends.count", friends.Count));
        ImGui.SameLine();
        ImGui.TextDisabled(Loc.T("friends.split", offline, friends.Count - offline));

        ImGui.SetNextItemWidth(180);
        ImGui.InputTextWithHint("##search", Loc.T("search.hint"), ref search, 64);
        ImGui.SameLine();
        ImGui.SetNextItemWidth(140);
        ImGui.SliderInt(Loc.T("min.days"), ref minDays, 0, 365);
        ImGui.SameLine();
        ImGui.Checkbox(Loc.T("hide.nodata"), ref hideNoData);

        if (!string.IsNullOrEmpty(status)) ImGui.TextColored(Theme.Stale, status);

        if (friends.Count == 0)
        {
            ImGui.Separator();
            ImGui.TextWrapped(Loc.T("empty"));
            return;
        }

        var rows = friends
            .Select(f => (Friend: f, Off: tracker.OfflineFor(f)))
            .Where(r => search.Length == 0 || r.Friend.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
            .Where(r => !(hideNoData && r.Off is null))
            .Where(r => r.Off is null ? minDays == 0 : r.Off.Value.TotalDays >= minDays)
            .OrderByDescending(r => r.Off?.TotalSeconds ?? -1)
            .ToList();

        if (ImGui.BeginTable("##friends", 4, ImGuiTableFlags.RowBg | ImGuiTableFlags.ScrollY | ImGuiTableFlags.BordersInnerH))
        {
            ImGui.TableSetupColumn(Loc.T("col.name"), ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn(Loc.T("col.world"), ImGuiTableColumnFlags.WidthFixed, 110);
            ImGui.TableSetupColumn(Loc.T("col.lastseen"), ImGuiTableColumnFlags.WidthFixed, 130);
            ImGui.TableSetupColumn("##actions", ImGuiTableColumnFlags.WidthFixed, 90);
            ImGui.TableSetupScrollFreeze(0, 1);
            ImGui.TableHeadersRow();

            foreach (var (f, off) in rows)
            {
                ImGui.TableNextRow();
                ImGui.TableNextColumn(); ImGui.TextUnformatted(f.Name);
                ImGui.TableNextColumn(); ImGui.TextUnformatted(f.HomeWorldName);
                ImGui.TableNextColumn();
                var color = f.IsOnline ? Theme.Online
                          : off is null ? Theme.Ghost with { W = 0.5f }
                          : Theme.ForOffline(off.Value.TotalDays, config.StaleAfterDays, config.DormantAfterDays);
                ImGui.TextColored(color, FriendTracker.Format(off));
                ImGui.TableNextColumn();

                ImGui.PushID((int)(f.ContentId & 0x7FFFFFFF));
                ImGui.PushStyleColor(ImGuiCol.Button, Theme.Remove with { W = 0.75f });
                ImGui.BeginDisabled(f.IsOnline);
                if (ImGui.SmallButton(Loc.T("btn.remove")))
                {
                    if (config.ConfirmBeforeRemove) { pending = f; openConfirm = true; }
                    else DoRemove(f);
                }
                ImGui.EndDisabled();
                ImGui.PopStyleColor();
                ImGui.PopID();
            }
            ImGui.EndTable();
        }

        DrawConfirm();
    }

    private void DrawConfirm()
    {
        if (pending is not { } f) return;

        // Open here (outside the per-row PushID) so Open and Begin share the same ID stack.
        // "###" keeps the popup identity fixed while the title text is translated.
        if (openConfirm) { ImGui.OpenPopup("###confirm"); openConfirm = false; }
        if (ImGui.BeginPopupModal($"{Loc.T("confirm.title")}###confirm", ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.Text(Loc.T("confirm.text", f.Name, f.HomeWorldName));
            ImGui.TextDisabled(Loc.T("confirm.warn"));
            ImGui.Spacing();

            ImGui.PushStyleColor(ImGuiCol.Button, Theme.Remove);
            if (ImGui.Button(Loc.T("btn.remove"), new Vector2(120, 0)))
            {
                DoRemove(f);
                pending = null;
                ImGui.CloseCurrentPopup();
            }
            ImGui.PopStyleColor();
            ImGui.SameLine();
            if (ImGui.Button(Loc.T("btn.cancel"), new Vector2(120, 0)))
            {
                pending = null;
                ImGui.CloseCurrentPopup();
            }
            ImGui.EndPopup();
        }
    }

    private void DoRemove(FriendEntry f)
    {
        status = source.TryRemove(f)
            ? Loc.T("status.removed", f.Name)
            : Loc.T("status.notwired");
    }
}
