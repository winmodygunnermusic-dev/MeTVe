# MeTVe — Nostalgia TV Channels

MeTVe is an open-source classic ASP.NET Web Forms project for a nostalgic multi-channel television control room. It targets .NET Framework 4.0-era hosting and avoids SPA frameworks and mandatory WebSockets.

**Version:** 0.1.0-alpha  
**License:** MIT

## Included

- Multi-channel operator dashboard and viewer page.
- Channel creation and cloning over HTTP.
- JSON and XMLTV EPG export.
- HTTP polling; no WebSocket service is required.
- JSON-backed demo mode for local evaluation.
- Optional SQL Server transactional persistence for channel/state operations.
- SQL Server schema foundations for media, schedules, streams, EPG, interaction, advertising, subscriptions, users and audit data.

## Persistence

Without a configured `MeTVe` connection string, the application uses `App_Data/platform-state.json` as a single-process demo store.

For SQL Server, run `Database/001_InitialSchema.sql` and configure the `MeTVe` connection string in Web.config. SQL mode stores the current state graph transactionally and mirrors channel records into a normalized table with unique channel-name and slug constraints. See [SQL-SERVER-SETUP.md](SQL-SERVER-SETUP.md).

The current alpha has not yet migrated every domain service to the normalized schema. Media ingest, supervised broadcast playout, HLS/RTMP, production authentication, payments and SMS are not production complete.

## EPG

- JSON: `Api/PlatformApi.ashx?action=epgjson`
- XMLTV: `Api/PlatformApi.ashx?action=epgxmltv`
- Optional channel filter: `&channelId=<channel-id-or-slug>`
- Optional UTC range: `&fromUtc=2026-12-25T00:00:00Z&toUtc=2026-12-28T00:00:00Z`

EPG exports reflect persisted schedule data; they do not prove a real playout engine is on air.

## Runtime and legacy compatibility

- ASP.NET Web Site / Web Forms, C# App_Code, .NET Framework 4.0 target.
- XMLHttpRequest polling and traditional HTTP requests.
- Basic HTML remains available without JavaScript; live refresh requires JavaScript.
- XP/Vista clients may require a separate external player for streams; modern HLS playback must not be assumed.
- Use a supported Windows Server release for production hosting. XP/Vista are end-of-life client targets, not modern server platforms.

See [DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md) for verified scope and remaining work.
