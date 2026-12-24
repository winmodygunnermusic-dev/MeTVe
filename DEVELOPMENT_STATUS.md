# Development Status — MeTVe 0.1.0-alpha

Updated: 2026-12-25

## Completed in repository
- Classic ASP.NET Web Site structure with .aspx pages and C# App_Code.
- HTTP handler API endpoint at Api/PlatformApi.ashx.
- Browser-side dashboard/viewer scripts using XMLHttpRequest-based requests and polling.
- JSON-backed demo state under App_Data (created on first run).
- Seed data for channels, media, schedules, overlays, polls, viewer messages, and analytics simulation.
- Legacy source-package staging script.

## Incomplete / not verified
- SQL Server persistence and normalized production database migrations.
- Production authentication, password recovery, CSRF defenses, and role authorization audit.
- Real FFmpeg media ingest/transcoding and supervised playout.
- Real RTMP/HLS output, input switching, and Windows Media-compatible streaming service.
- Production SMS gateway, payment processing, subscriptions, and external integrations.
- End-to-end tests on Windows XP SP3, Vista SP2, Windows 7 SP1, Windows 8.1, and Windows 10.
- Build/compilation validation on a Windows machine with the target .NET Framework toolchain.

## Known risks
- PlatformRepository persists demo state as a JSON file; it is not a SQL Server repository.
- The API channel-creation path and error handling need validation and hardening before production use.
- UI and engine contain simulation behavior; viewer counts, revenue, and stream health are not production telemetry.
- Legacy operating systems and browsers lack many current security updates; do not expose test deployments directly to the public internet.

## Files changed for alpha preparation
- VERSION.txt
- README.md
- LEGACY-DEPLOYMENT.md
- build-legacy-release.cmd
- RELEASE-NOTES-ALPHA.txt
- ALPHA-TESTING.md
- DEVELOPMENT_STATUS.md

## Tests performed
- Repository structure and source files inspected through GitHub.
- No Windows compilation, IIS deployment, database integration, or runtime tests performed in this environment.

## Deployment requirements
- Windows host with compatible .NET Framework 4.x and ASP.NET/IIS enabled.
- Writable App_Data directory.
- Isolated test environment and backups.
