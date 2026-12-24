# MeTVe 0.1.0-alpha.1 — Legacy Windows Deployment

## Compatibility matrix

| Operating system | Intended use | Hosting notes |
|---|---|---|
| Windows XP SP3 | Legacy desktop client / isolated test host | IIS 5.1 and ASP.NET 4.x availability/configuration are limited. |
| Windows Vista SP2 | Legacy desktop client / isolated test host | IIS 7.x; install the matching ASP.NET feature. |
| Windows 7 SP1 | Client and test host | IIS 7.5; enable ASP.NET 4.x. |
| Windows 8.1 | Client and test host | IIS 8.5; enable ASP.NET 4.x. |
| Windows 10 | Client and test host | IIS 10 optional feature; enable ASP.NET 4.x. |

This table describes intended compatibility, not a claim that every edition, browser, patch level, or server configuration has been tested. The application targets classic ASP.NET / .NET Framework 4.0. A Windows desktop being able to browse the site does not mean it is a suitable or supported production server. Use a supported Windows Server platform for production; XP and Vista are end-of-life and should be isolated.

## Requirements

- IIS version available for the selected Windows edition
- ASP.NET 4.x and .NET Framework 4.x components enabled
- Read access to application files
- Write access for the IIS application identity to `App_Data` only
- A browser with JavaScript enabled for live dashboard refresh; basic page access remains HTML-based

## Deployment

1. Run `build-legacy-release.cmd` on a Windows machine with `cmd.exe`.
2. Locate `release\MeTVe-0.1.0-alpha.1-legacy-web\`.
3. Copy the staged folder to the IIS web root.
4. Create an IIS application/site and select the classic ASP.NET-capable application pool configuration appropriate to that OS.
5. Grant the application identity modify/write permission on `App_Data`; do not grant broad write access to the whole site.
6. Browse to `Default.aspx`.
7. Check `Api/PlatformApi.ashx?action=dashboard` and verify the dashboard loads without API errors.

## Legacy browser behavior

- The UI avoids modern JavaScript frameworks and uses XMLHttpRequest polling.
- On IE8-era browsers, use click-to-schedule instead of relying on drag-and-drop.
- XP/Vista-era browsers may not support modern TLS, codecs, or HLS playback. Use a separately installed, maintained external player for compatible stream formats; no Flash dependency is required.
- Do not expose an XP/Vista host directly to the public internet.

## Alpha limitations

This release is a functional UI and simulation baseline, not a production broadcast headend. Streaming protocol outputs, transcoding, SQL Server integration, production authentication, payments, and third-party SMS are not claimed as operational in this package. State is file-backed JSON. Back up `App_Data` before upgrades.

## Troubleshooting

- **ASP.NET page downloads as text / 404:** verify ASP.NET 4.x is installed and registered with IIS for that OS.
- **API returns 500:** inspect the IIS/.NET event and application logs locally; never publish stack traces or secrets.
- **State does not save:** verify the application identity has write permission on `App_Data` and that the folder is not read-only.
- **Dashboard appears stale:** verify the API endpoint directly and check browser JavaScript compatibility.
