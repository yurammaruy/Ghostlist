using System;
using System.Collections.Generic;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.UI.Info;
using Lumina.Excel.Sheets;

namespace Ghostlist;

/// <summary>
/// The ONLY file that touches game memory. Everything else works with <see cref="FriendEntry"/>.
///
/// IMPORTANT: this class was written without being compiled against the current
/// FFXIVClientStructs. Lines marked VERIFY use names recalled from memory; struct members
/// get renamed between Dalamud API levels, so open the generated definitions in your IDE
/// (InfoProxyFriendList / InfoProxyCommonList.CharacterData) and fix them if the build complains.
/// </summary>
public sealed class GameFriendSource
{
    private readonly IDataManager data;
    private readonly IPluginLog log;

    /// <summary>
    /// Flip to true once <see cref="TryRemove"/> is wired to the game's remove-friend call.
    /// While false the UI disables the Remove button instead of pretending it worked.
    /// </summary>
    public const bool RemoveSupported = false;

    public GameFriendSource(IDataManager data, IPluginLog log)
    {
        this.data = data;
        this.log = log;
    }

    public unsafe List<FriendEntry> Read()
    {
        var result = new List<FriendEntry>();

        var proxy = InfoProxyFriendList.Instance();            // VERIFY
        if (proxy == null) return result;

        var worlds = data.GetExcelSheet<World>();
        var count = proxy->InfoProxyCommonList.GetEntryCount(); // VERIFY

        for (uint i = 0; i < count; i++)
        {
            var e = proxy->InfoProxyCommonList.GetEntry(i);     // VERIFY
            if (e == null) continue;

            var worldId = (ushort)e->HomeWorld;                 // VERIFY
            var worldName = worlds.TryGetRow(worldId, out var w) ? w.Name.ToString() : "?";
            var online = e->State != 0;                         // VERIFY: online flag / status field

            result.Add(new FriendEntry(e->ContentId, e->NameString, worldId, worldName, online)); // VERIFY NameString
        }

        return result;
    }

    /// <summary>
    /// Removes a friend through the game's own code path (the same thing the
    /// "Remove Friend" entry in the friend list context menu does).
    /// Not implemented yet: find the function in FFXIVClientStructs (or add a signature),
    /// call it here, then set <see cref="RemoveSupported"/> to true.
    /// </summary>
    public bool TryRemove(FriendEntry friend)
    {
        log.Warning("Remove requested for {Name}@{World} but TryRemove is not wired up yet.", friend.Name, friend.HomeWorldName);
        return false;
    }
}
