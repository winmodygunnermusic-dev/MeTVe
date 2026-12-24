# Development Status — MeTVe 0.1.0-alpha

Updated: 2026-12-25

## Implemented in the repository

- Classic ASP.NET Web Site structure with .aspx pages and C# App_Code.
- HTTP handler API endpoint at Api/PlatformApi.ashx; browser polling uses HTTP requests.
- JSON-backed demo state under App_Data (created on first run).
- Seed data for channels, media, schedules, overlays, polls, viewer messages, and analytics demonstrations.
- Channel creation now validates name length, duplicate names/slugs, and slug content; channel IDs use GUIDs.
- Channel cloning uses unique IDs and a unique copy slug.
- Schedule-backed JSON EPG export.
- Schedule-backed XMLTV EPG export, with channel filtering and bounded UTC date ranges.
- MIT license, contribution guide, and security reporting policy.
- Legacy source-package staging script.

## Incomplete / not verified

- SQL Server persistence and normalized production database migrations.
- Production authentication, password recovery, CSRF defenses, and server-side role authorization audit.
- Real FFmpeg media ingest/transcoding and supervised playout.
- Real RTMP/HLS output, input switching, and Windows Media-compatible streaming service.
- Production SMS gateway, payment processing, subscriptions, and external integrations.
- End-to-end tests on Windows XP SP3, Vista SP2, Windows 7 SP1, Windows 8.1, and Windows 10.
- Build/compilation validation on a Windows machine with the target .NET Framework toolchain.
- Automated tests for channel creation and EPG exports.

## Known risks

- PlatformRepository persists demo state as a JSON file; it is not a SQL Server repository.
- JSON file persistence is a single-process demo store and is not suitable for multi-node production use.
- The API still requires a complete authentication, authorization, CSRF, and rate-limiting review.
- Viewer counts, revenue, stream health, and playout state include simulation data.
- Legacy operating systems and browsers lack many current security updates; do not expose test deployments directly to the public internet.

## Tests performed

- Source files and repository structure inspected through GitHub.
- No Windows compilation, IIS deployment, SQL Server integration, browser matrix, or runtime end-to-end tests performed for this update.

## Deployment requirements

- Windows host with compatible .NET Framework 4.x and ASP.NET/IIS enabled.
- Writable App_Data directory.
- Isolated test environment and backups.
