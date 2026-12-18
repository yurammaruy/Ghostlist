using System;
using System.Collections.Generic;
using System.Linq;

namespace Ghostlist;

/// <summary>
/// Keeps "last seen online" per friend. The game only tells us who is online right now,
/// so Ghostlist records the moment it sees each friend online (and when they drop off).
/// Friends it has never seen online show as "No data yet" until they log in while the plugin runs.
/// </summary>
public sealed class FriendTracker
{
    private readonly Configuration config;
    private readonly GameFriendSource source;
    private HashSet<ulong> onlineLastTick = new();

    public IReadOnlyList<FriendEntry> Friends { get; private set; } = Array.Empty<FriendEntry>();

    public FriendTracker(Configuration config, GameFriendSource source)
    {
        this.config = config;
        this.source = source;
    }

    /// <returns>true if the config changed and should be saved.</returns>
    public bool Poll()
    {
        var list = source.Read();
        if (list.Count == 0) return false; // list not loaded yet; keep the previous snapshot

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var onlineNow = new HashSet<ulong>();
        var dirty = false;

        foreach (var f in list)
        {
            if (config.KnownNames.GetValueOrDefault(f.ContentId) != f.Name)
            {
                config.KnownNames[f.ContentId] = f.Name;
                dirty = true;
            }

            if (f.IsOnline)
            {
                onlineNow.Add(f.ContentId);
                config.LastSeenUtc[f.ContentId] = now; // refreshed while online
                dirty = true;
            }
            else if (onlineLastTick.Contains(f.ContentId))
            {
                config.LastSeenUtc[f.ContentId] = now; // just went offline
                dirty = true;
            }
        }

        onlineLastTick = onlineNow;
        Friends = list;
        return dirty;
    }

    public TimeSpan? OfflineFor(FriendEntry f)
    {
        if (f.IsOnline) return TimeSpan.Zero;
        if (!config.LastSeenUtc.TryGetValue(f.ContentId, out var ts)) return null;
        return DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeSeconds(ts);
    }

    public static string Format(TimeSpan? t)
    {
        if (t is null) return Loc.T("t.nodata");
        var s = t.Value;
        if (s < TimeSpan.FromMinutes(1)) return Loc.T("t.online");
        if (s < TimeSpan.FromHours(1)) return Loc.T("t.min", (int)s.TotalMinutes);
        if (s < TimeSpan.FromDays(1)) return Loc.T("t.hour", (int)s.TotalHours);
        if (s < TimeSpan.FromDays(60)) return Loc.T("t.day", (int)s.TotalDays);
        if (s < TimeSpan.FromDays(730)) return Loc.T("t.month", (int)(s.TotalDays / 30));
        return Loc.T("t.year", (int)(s.TotalDays / 365));
    }
}
