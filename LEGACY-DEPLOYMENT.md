# MeTVe Legacy Deployment Guide

## Supported operating systems

- Windows XP SP3
- Windows Vista SP2
- Windows 7 SP1
- Windows 8
- Windows 8.1

## Required platform components

- .NET Framework 4.0 or later
- ASP.NET 4.x enabled
- IIS 5.1, IIS 6.0, IIS 7.x, or IIS 8.x depending on the operating system

## Deployment model

MeTVe ships as a classic ASP.NET Web Site package. It does not require `dotnet`, NuGet, or ASP.NET Core hosting. Deploy by copying the packaged folder contents to a web root or virtual directory.

## Deployment steps

1. Run `build-legacy-release.cmd`.
2. Copy `release\MeTVe-1.0-legacy-web\` to the target machine.
3. Create a new IIS Web Site or virtual directory that points to that folder.
4. Ensure the application runs under ASP.NET 4.x.
5. Grant write access to the site's `App_Data` folder so `platform-state.json` can be created and updated.
6. Browse to `Default.aspx` to initialize the platform.

## Notes for Windows XP and Vista

- Internet Explorer 8 and older browsers can use the dashboard, but the click-to-schedule fallback is more reliable than drag-and-drop.
- Keep the site in classic Web Site mode rather than attempting modern build pipelines.
- If JSON MIME types are missing in IIS, keep the included `Web.config`.

## Release contents

- Operator dashboard
- Viewer page
- JSON API handler
- Seeded MeTVe demo network data model
- Legacy-compatible CSS and JavaScript assets
- Release notes and version metadata
