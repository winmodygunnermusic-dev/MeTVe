# MeTVe 0.1.0-alpha

**Status:** Early test build — not production-ready.

This alpha establishes a legacy Windows web-client and hosting baseline for the MeTVe virtual television control panel. It is a source-based classic ASP.NET Web Site package. Broadcast, streaming, viewer, analytics, and interactive systems remain simulations unless explicitly connected to production services.

## Intended compatibility

| Windows version | Intended status | Notes |
|---|---|---|
| Windows XP SP3 | Legacy target | Requires a compatible .NET Framework 4.x installation and IIS 5.1 or a supported external IIS host. |
| Windows Vista SP2 | Legacy target | Requires .NET Framework 4.x and IIS 7. |
| Windows 7 SP1 | Legacy target | Requires .NET Framework 4.x and IIS 7.5. |
| Windows 8 / 8.1 | Legacy target | Requires .NET Framework 4.x and IIS 8 / 8.5. |
| Windows 10 | Target | Requires .NET Framework 4.x and IIS 10 or compatible hosting. |

The Windows version describes the intended host/client environment, not a promise that every browser, codec, or streaming protocol works on every listed system. Legacy browsers may not play modern HLS. Use a separately installed compatible media player where necessary.

## Alpha scope

- Classic ASP.NET Web Forms-style .aspx pages and C# App_Code.
- .NET Framework 4.0 target; no ASP.NET Core, SPA framework, WebSocket requirement, or modern JavaScript dependency.
- HTTP handler API and XMLHttpRequest polling.
- File-backed JSON state in App_Data for the demo platform.
- Seeded channels, schedules, media metadata, viewer interactions, overlays, and analytics simulation.
- Source package staging through build-legacy-release.cmd.

## Known limitations

- The web repository uses JSON file persistence, not the SQL Server schema in the larger product specification.
- Broadcast outputs and playout are modeled/simulated; this alpha does not provide a verified FFmpeg service, RTMP ingest, HLS segmenter, or 24/7 supervised playout.
- Authentication and production-grade role enforcement must be audited before exposing the site to a network.
- No automated build or Windows-version matrix test has been run by this release preparation.
- The package script stages source; it does not compile or create a signed installer.

## Installation for evaluation

1. Use a disposable Windows VM or isolated IIS test server.
2. Install a supported .NET Framework 4.x runtime and enable ASP.NET/IIS.
3. Copy the staged package to a writable application directory.
4. Grant the IIS application identity write access to App_Data.
5. Browse to Default.aspx.
6. Verify the JSON API and state persistence before testing other modules.
7. Do not use real viewer data, payment data, or production streams.

## Feedback

Report the Windows edition/service pack, browser version, .NET Framework version, IIS version, reproduction steps, and sanitized logs. Never include passwords, session cookies, or private stream keys.


## New 0.1.0-alpha EPG checks

- Open `Api/PlatformApi.ashx?action=epgjson` and confirm the response contains channel and programme data from the persisted schedule.
- Open `Api/PlatformApi.ashx?action=epgxmltv` and confirm it returns an XMLTV `<tv>` document with channel and programme elements.
- Filter using a known channel ID or slug with `&channelId=...`.
- Request a bounded UTC interval using `&fromUtc=2026-12-25T00:00:00Z&toUtc=2026-12-27T00:00:00Z`.
- Confirm malformed dates, unknown channels, reversed ranges, and ranges longer than 31 days return an error response.
- Create a channel with a duplicate name and confirm the API rejects it; create a unique channel and confirm it appears after reloading the application.

These are manual test instructions. They have not yet been executed against a running IIS instance.
