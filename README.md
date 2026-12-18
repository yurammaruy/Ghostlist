<p align="center"><img src="assets/banner.png" alt="Ghostlist"></p>

# Ghostlist

A [Dalamud](https://github.com/goatcorp/Dalamud) plugin for FINAL FANTASY XIV that shows **how long each friend has been offline** and lets you **remove inactive friends** from your friend list, one at a time, with a confirmation step.

> Português: veja [README.pt-BR.md](README.pt-BR.md).

## Features

- Reads your in-game friend list and shows name, world and last seen.
- Colors by inactivity: online (green), recent, stale (amber, 30+ days), dormant (red, 90+ days). Thresholds are configurable.
- Search, minimum-days filter, sorted by longest offline first.
- UI in **Português (default), English, 日本語, Deutsch and Français**, switchable in the Language tab.
- **Remove** button with a confirmation dialog. No bulk or automatic deletion, by design.

## How "last seen" works

The game exposes who is online right now, not a login timestamp. Ghostlist records the moment it sees each friend online or going offline and stores it locally. Friends it has not yet seen online show **No data yet** until they log in while the plugin is running. Data is stored only in your own Dalamud plugin config.

## Install

Add this custom repository in Dalamud (`/xlsettings` > Experimental > Custom Plugin Repositories), then install Ghostlist from the plugin installer:

```
https://raw.githubusercontent.com/yurammaruy/Ghostlist/main/repo.json
```

Open it with `/ghostlist` or from the installer.

## Build

```
git clone https://github.com/yurammaruy/Ghostlist
cd Ghostlist
dotnet build Ghostlist/Ghostlist.csproj -c Release
```

The package is written to `Ghostlist/bin/Release/Ghostlist/latest.zip`. Releases are built by GitHub Actions when you push a tag such as `v0.1.0`.

Before the first build, check that the SDK version in `Ghostlist.csproj` matches the current [SamplePlugin](https://github.com/goatcorp/SamplePlugin).

## Status / roadmap

- [x] UI, tracking, persistence, confirmation flow
- [ ] Verify `GameFriendSource.Read()` against the current FFXIVClientStructs (lines marked `VERIFY`)
- [ ] Wire `GameFriendSource.TryRemove()` to the game's remove-friend call and set `RemoveSupported = true`
- [ ] Optional: read the game's own "last online" value if it can be found, instead of tracking it
- [x] Localization: PT-BR (default), EN, JA, DE, FR (`Loc.cs`; PRs for fixes welcome)

## Disclaimer

Third-party plugins are not supported by Square Enix. This plugin only reads and edits your own friend list, but use it at your own risk.

## License

MIT, see [LICENSE](LICENSE). FINAL FANTASY is a registered trademark of Square Enix; this project is unaffiliated.
