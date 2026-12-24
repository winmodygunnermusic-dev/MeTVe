# MeTVe — Nostalgia TV Channels

**Release:** `0.1.0-alpha.1` · **Channel:** Alpha · **Target:** classic ASP.NET Web Forms / .NET Framework 4.0

MeTVe is a legacy-friendly, browser-based virtual television network and operator console. This alpha is intended for evaluation and feedback on older Windows desktops as well as current Windows systems.

## Windows compatibility

| Windows | Intended client support | Notes |
|---|---|---|
| Windows XP SP3 | Yes, legacy browser profile | IE8-era layout; use an external player for streams unsupported by the browser. |
| Windows Vista SP2 | Yes | Legacy browser profile; keep TLS and browser limitations in mind. |
| Windows 7 SP1 | Yes | Legacy and modern-browser options depend on installed browser version. |
| Windows 8.1 | Yes | Legacy-compatible UI and HTTP polling. |
| Windows 10 | Yes | Current supported browser recommended. |

The web application uses classic ASP.NET Web Site conventions, C# compatible with .NET Framework 4.0, HTML/CSS, and XMLHttpRequest polling. It does not require React, a SPA framework, WebSockets, Node.js, or ASP.NET Core.

**Important distinction:** client compatibility is not the same as server support. Hosting requires IIS plus ASP.NET/.NET Framework 4.x components available for the selected Windows edition. XP/Vista are obsolete and should only be used in isolated test environments. For production hosting, use a supported Windows Server release. Browser playback capabilities vary: do not assume IE on XP/Vista can decode HLS or modern codecs.

## Included in this alpha

- Operator dashboard and viewer page
- Seeded multi-channel network state
- JSON HTTP API and periodic polling
- Channel operations and simulated broadcast states
- Media catalog metadata and sample assets
- Schedule grid, filler/loop behavior, and as-run simulation
- Live-assist and emergency-override simulation
- Chat/SMS-style messages, polls, moderation, and dashboard metrics
- Classic-browser click-to-schedule fallback
- IIS deployment files and a legacy release packaging script

## Known alpha limitations

- The current backend is a demo/simulation platform. RTMP, HLS, WebRTC, NDI, SRT, satellite, and Windows Media outputs are configuration/status models, not active encoder pipelines.
- Media upload/transcoding, production-grade SQL Server persistence, secure multi-user authentication, payment processing, and external SMS gateways are not represented as completed production features in this alpha.
- State persistence currently uses `App_Data/platform-state.json`; protect this directory and grant the application pool only the write access it needs.
- Legacy Windows/browser combinations are not all available for automated testing in CI. Test on the actual target machine before deployment.

## Run locally / deploy

1. Install IIS and the ASP.NET/.NET Framework 4.x feature supported by the target Windows edition.
2. Copy the application folder to the IIS site root.
3. Configure the application as a classic ASP.NET Web Site/application using the appropriate application pool settings for that OS.
4. Grant write permission to `App_Data` for the application identity.
5. Browse to `Default.aspx` and verify the dashboard and `Api/PlatformApi.ashx?action=dashboard` endpoint.

For package staging, run `build-legacy-release.cmd` from a Windows command prompt. See `LEGACY-DEPLOYMENT.md` and `ALPHA-RELEASE-NOTES.md`.

## Project layout

- `Default.aspx` — operator control panel
- `Viewer.aspx` — viewer-facing channel experience
- `Api/PlatformApi.ashx` — JSON HTTP endpoint
- `App_Code/` — models, seed data, repository, engine, and API handler
- `Content/` and `Scripts/` — lightweight UI assets
- `App_Data/` — runtime state file (created/updated by the app)
- `build-legacy-release.cmd` — deployable source-package staging
- `DEVELOPMENT_STATUS.md` — verified scope and remaining work

## Alpha feedback

Please report OS/browser version, exact steps, expected result, and actual result with bug reports. Do not include passwords, personal data, or production credentials.
