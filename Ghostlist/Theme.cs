using System.Numerics;

namespace Ghostlist;

/// <summary>In-game visual identity. Colors are RGBA (0-1) and match assets/brand-sheet.png.</summary>
public static class Theme
{
    public static readonly Vector4 Midnight = new(0.149f, 0.110f, 0.290f, 1f); // #261C4A
    public static readonly Vector4 Void     = new(0.078f, 0.059f, 0.157f, 1f); // #140F28
    public static readonly Vector4 Ghost    = new(0.941f, 0.922f, 1.000f, 1f); // #F0EBFF
    public static readonly Vector4 Violet   = new(0.486f, 0.361f, 1.000f, 1f); // #7C5CFF
    public static readonly Vector4 Remove   = new(1.000f, 0.361f, 0.478f, 1f); // #FF5C7A
    public static readonly Vector4 Online   = new(0.369f, 0.839f, 0.549f, 1f); // #5ED68C
    public static readonly Vector4 Stale    = new(1.000f, 0.722f, 0.302f, 1f); // #FFB84D

    public static Vector4 ForOffline(double days, int staleDays, int dormantDays) =>
        days >= dormantDays ? Remove : days >= staleDays ? Stale : Ghost;
}
