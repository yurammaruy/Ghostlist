namespace Ghostlist;

public readonly record struct FriendEntry(
    ulong ContentId,
    string Name,
    ushort HomeWorldId,
    string HomeWorldName,
    bool IsOnline);
