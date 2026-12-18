using System;
using System.Collections.Generic;
using Dalamud.Configuration;

namespace Ghostlist;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;

    /// <summary>ContentId -> last time (UTC unix seconds) Ghostlist saw this friend online.</summary>
    public Dictionary<ulong, long> LastSeenUtc { get; set; } = new();

    /// <summary>ContentId -> last known name, so removed/renamed friends stay readable in logs.</summary>
    public Dictionary<ulong, string> KnownNames { get; set; } = new();

    /// <summary>Highlight friends offline for at least this many days.</summary>
    public int StaleAfterDays { get; set; } = 30;

    /// <summary>Highlight friends offline for at least this many days as dormant.</summary>
    public int DormantAfterDays { get; set; } = 90;

    /// <summary>UI language. Portuguese by default.</summary>
    public Lang Language { get; set; } = Lang.Pt;

    public bool ConfirmBeforeRemove { get; set; } = true;
}
