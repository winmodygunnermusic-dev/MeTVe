# MeTVe

MeTVe is a classic ASP.NET Web Site that simulates a multi-channel cable TV network in a browser. The legacy web control panel targets classic C# and ASP.NET and avoids modern SPA frameworks and mandatory WebSockets.

## Alpha release

Current alpha line: **0.1.0-alpha**. See ALPHA-TESTING.md, DEVELOPMENT_STATUS.md, and RELEASE-NOTES-ALPHA.txt before installing.

Intended Windows environments:
- Windows XP SP3
- Windows Vista SP2
- Windows 7 SP1
- Windows 8 / 8.1
- Windows 10

Compatibility depends on the installed .NET Framework, IIS/ASP.NET components, browser, codecs, and service pack. XP/Vista are legacy targets and should be evaluated only in isolated environments.

## Included

- Multi-channel playout simulation with scheduled and live states
- Media library and media metadata
- Fixed-start scheduling, filler automation, loop behavior, delay simulation, as-run logs, and emergency override
- Live assist / manual takeover simulation with overlays
- Viewer chat, SMS-style messages, polls, and moderation simulation
- Campaign, monetization, sync, audit, health, and role dashboards
- Channel clone and JSON export workflows
- Drag-and-drop scheduling plus click-to-schedule fallback for older browser environments
- Source package staging for legacy IIS deployment

## Project structure

- Default.aspx: operator control panel
- Viewer.aspx: viewer-facing channel experience
- Api/PlatformApi.ashx: JSON API endpoint
- App_Code/: classic ASP.NET domain models, seed data, repository, engine, and handler implementation
- Content/app.css: styling for operator and viewer pages
- Scripts/app.js: operator dashboard behavior
- Scripts/viewer.js: viewer behavior
- App_Data/platform-state.json: auto-generated persisted state after first run
- build-legacy-release.cmd: stages the alpha source package

## Runtime model

- Classic ASP.NET Web Site layout for IIS / Visual Studio Web Site hosting
- targetFramework 4.0 in Web.config
- JSON file persistence in App_Data for the demo platform
- HTTP handler API and XMLHttpRequest polling; no WebSocket dependency
- Rule-based simulations, not production broadcast integrations

## Build and deploy

1. Run build-legacy-release.cmd on Windows.
2. The script creates release\MeTVe-0.1.0-alpha-legacy-web\.
3. Deploy that folder to an isolated IIS test site with ASP.NET 4.x enabled.
4. Follow LEGACY-DEPLOYMENT.md.

The script stages source files; it does not compile or create a signed installer. Runtime and OS compatibility have not yet been verified on the full Windows matrix.
