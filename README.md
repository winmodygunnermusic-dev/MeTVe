# MeTVe

MeTVe is a classic ASP.NET Web Site that simulates a multi-channel cable TV network in a browser. It targets a legacy-friendly C# / ASP.NET stack for Windows XP, Vista, 7, 8, and 8.1 with no external AI or cloud service dependencies.

## What is included

- Multi-channel playout simulation with scheduled and live states
- SD / HD / Full HD / UHD media metadata support
- Media library with MP4, MOV, AVI, MPEG-2, TS, MKV, and WebM sample assets
- Fixed-start scheduling, filler automation, loop behavior, delay simulation, as-run logs, and emergency override
- Live assist / manual takeover simulation with overlays and low-latency output profiles
- Viewer chat, SMS-style messages, polls, and moderation simulation
- Campaign, monetization, sync, audit, health, and role dashboards
- Channel clone and JSON export workflows
- Drag-and-drop scheduling plus click-to-schedule fallback for older browser environments
- Release packaging for legacy IIS deployment

## Project structure

- `Default.aspx`: operator control panel
- `Viewer.aspx`: viewer-facing channel experience
- `Api/PlatformApi.ashx`: JSON API endpoint
- `App_Code/`: classic ASP.NET domain models, seed data, repository, engine, and handler implementation
- `Content/app.css`: styling for operator and viewer pages
- `Scripts/app.js`: operator dashboard behavior
- `Scripts/viewer.js`: viewer behavior
- `App_Data/platform-state.json`: auto-generated persisted state after first run
- `build-legacy-release.cmd`: stages a deployable release package
- `RELEASE-NOTES-1.0.txt`: release notes for the legacy package
- `LEGACY-DEPLOYMENT.md`: Windows XP/Vista/7/8/8.1 deployment guide

## Runtime model

- Classic ASP.NET Web Site layout, suitable for IIS or Visual Studio Web Site hosting
- `targetFramework="4.0"` for broad legacy deployment compatibility across Windows XP SP3 through Windows 8.1 era systems
- State persistence uses a JSON file under `App_Data`
- Automation features are rule-based simulations, not AI integrations
- Deployment model is source-based Web Site publishing so the package can run even without modern SDK tooling

## How to run

1. Open the folder as an ASP.NET Web Site in Visual Studio, or point IIS / IIS Express / classic IIS at the folder.
2. Ensure .NET Framework 4.x ASP.NET is enabled.
3. Browse to `Default.aspx`.
4. The first run will create `App_Data/platform-state.json` from the seeded demo network.

## Build and release

1. Run `build-legacy-release.cmd`.
2. The script creates `release\MeTVe-1.0-legacy-web\`.
3. Deploy that folder to IIS as a Web Site or virtual directory.
4. For older systems, follow `LEGACY-DEPLOYMENT.md`.

## Notes

- The operator panel is optimized for classic desktop browsers with XMLHttpRequest-based polling and simple DOM updates.
- Drag-and-drop scheduling is implemented, and the same flow also works by clicking an asset and then clicking a timeline cell.
- The backend is a simulation layer, so output protocols such as RTMP, HLS, WebRTC, NDI, SRT, UDP, and satellite-ready paths are modeled as configurable channel outputs rather than real encoder bindings.
- This workspace did not contain `msbuild` or `aspnet_compiler`, so the packaged release is a deployable Web Site release rather than a precompiled binary release.
