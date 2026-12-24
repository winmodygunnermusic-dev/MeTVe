# MeTVe — Nostalgia TV Channels

MeTVe is an open-source, classic ASP.NET Web Forms project for exploring a nostalgic multi-channel television control room. The web application targets .NET Framework 4.0-era hosting and avoids SPA frameworks and mandatory WebSockets.

**Version:** 0.1.0-alpha  
**License:** MIT (see [LICENSE](LICENSE))

## What is included

- Multi-channel control-room dashboard and viewer page.
- Channel creation, cloning, and portable channel JSON export.
- Media catalog, programme schedule, filler planning, and timeline snapshots.
- JSON Electronic Programme Guide (EPG).
- XMLTV EPG export for compatible guide applications.
- HTTP polling API; no WebSocket service is required.
- Viewer message, SMS-style message, poll, overlay, and campaign demonstrations.
- Audit and operator status views.

The EPG endpoints read the current persisted schedule and are exports of the demo schedule data. They do not prove that a real playout engine is broadcasting the listed programmes.

## EPG endpoints

The API handler is available at `Api/PlatformApi.ashx`.

- JSON: `Api/PlatformApi.ashx?action=epgjson`
- XMLTV: `Api/PlatformApi.ashx?action=epgxmltv`
- Filter by channel: append `&channelId=<channel-id-or-slug>`
- Set a UTC range: append `&fromUtc=2026-12-25T00:00:00Z&toUtc=2026-12-28T00:00:00Z`

The default range is the current UTC day through the following seven days. Requested ranges must be positive and no longer than 31 days. Schedule entries are included when they overlap the requested range.

## Technology and runtime

- ASP.NET Web Site / Web Forms style project.
- C# source in `App_Code`.
- .NET Framework 4.0 target in `Web.config`.
- XMLHttpRequest-based HTTP API and polling.
- JSON file persistence in `App_Data/platform-state.json` for the demo application.

## Important limitations

This alpha is not a complete production television network. It does not yet include SQL Server persistence, real FFmpeg ingest/transcoding, supervised automated playout, production HLS/RTMP output, production authentication/authorization, payment processing, or a real SMS gateway. Dashboard audience, revenue, health, and broadcast state include simulated/demo values.

The intended legacy Windows client environments are XP SP3, Vista SP2, Windows 7 SP1, Windows 8/8.1, and Windows 10, subject to the installed .NET Framework, IIS components, browser, codecs, and service packs. These targets have not been verified as an OS compatibility matrix. Modern server components must not be assumed to run natively on XP or Vista.

## Build and deployment

1. Use a Windows development machine with a compatible .NET Framework 4.x / Visual Studio toolchain.
2. Run `build-legacy-release.cmd` to stage the source package.
3. Follow [LEGACY-DEPLOYMENT.md](LEGACY-DEPLOYMENT.md).
4. Keep test deployments isolated and back up `App_Data` before upgrades.

The staging script packages source; it does not compile a binary or create a signed installer.

## Open source

MeTVe is distributed under the MIT License. See [CONTRIBUTING.md](CONTRIBUTING.md) for the contribution workflow and [SECURITY.md](SECURITY.md) for vulnerability reporting.
