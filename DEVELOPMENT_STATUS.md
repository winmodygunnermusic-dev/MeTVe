# Development Status — MeTVe 0.1.0-alpha

Updated: 2026-12-25

## Implemented in this update

- Added optional SQL Server persistence for the existing PlatformState model.
- SQL read-modify-write uses serializable transactions and update/hold locks to coordinate IIS workers.
- Added normalized Channels synchronization with unique name and slug constraints.
- Channel creation now builds a clean definition rather than cloning the first seeded channel, and handles an empty channel list.
- JSON demo persistence uses a temporary file and replacement.
- Added a versioned SQL Server schema for channel, media, schedule, stream, EPG, graphics, interaction, advertising, subscription, user, session and audit domains.
- Added SQL setup, permissions, backup and restore documentation.
- Write API actions require HTTP POST; server exception details are logged instead of returned to clients.
- Web.config now provides an optional SQL connection string and HLS MIME mappings.

## Existing functionality retained

- ASP.NET Web Forms / C# App_Code targeting .NET Framework 4.0.
- HTTP handler and XMLHttpRequest polling; no WebSocket dependency.
- JSON demo mode when no SQL connection string is configured.
- Existing operator dashboard, viewer page and JSON/XMLTV EPG exports.

## Incomplete / not verified

- SQL mode persists the full legacy state graph and mirrors Channels. Other normalized tables are schema foundations, not yet wired to the media, playout, identity, EPG, interactivity or monetization services.
- Production authentication, password recovery, CSRF token enforcement, and server-side role authorization remain incomplete.
- Media upload/ingest, FFmpeg processing, supervised playout, and real HLS/RTMP output remain incomplete.
- SMS gateway, production chat moderation, payment processing and subscription enforcement remain incomplete.
- SQL Server migration, Windows .NET Framework compilation, IIS deployment, and legacy browser matrix have not been run in this environment.

## Known risks

- SQL mode requires the schema script and a valid connection string.
- The API is not suitable for public deployment until authentication, authorization, CSRF, rate limiting and input-size controls are completed.
- JSON fallback is single-process only.
- Viewer counts, revenue, stream health and playout state still include simulated data.

## Files created or modified

- Added: `App_Code/SqlPlatformStore.cs`
- Added: `Database/001_InitialSchema.sql`
- Added: `SQL-SERVER-SETUP.md`
- Modified: `App_Code/PlatformRepository.cs`
- Modified: `App_Code/PlatformApi.cs`
- Modified: `Web.config`
- Modified: `README.md`
- Modified: `DEVELOPMENT_STATUS.md`

## Tests performed

- Inspected repository structure, Web.config, API handler, repository, models, dashboard page and client polling code.
- Static source review only. No Windows build, SQL Server connection, IIS runtime, browser matrix or end-to-end tests were available.

## Deployment requirements

- Supported Windows Server with IIS and ASP.NET / .NET Framework 4.x for hosting.
- SQL Server 2012+ recommended.
- Execute `Database/001_InitialSchema.sql` and configure the `MeTVe` connection string before using SQL mode.
- Grant write access only to App_Data when using JSON demo mode.
