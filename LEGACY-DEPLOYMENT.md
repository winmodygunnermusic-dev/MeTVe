# MeTVe Legacy Deployment Guide

## Intended Windows environments
- Windows XP SP3
- Windows Vista SP2
- Windows 7 SP1
- Windows 8
- Windows 8.1
- Windows 10

These are intended host/client environments, not a guarantee that every browser, codec, or streaming protocol works on each OS. The web application requires a compatible .NET Framework 4.x installation and ASP.NET/IIS components. XP/Vista should be tested only in isolated environments.

## Required platform components
- .NET Framework 4.x compatible with the target OS
- ASP.NET 4.x enabled
- IIS version available for the target OS (IIS 5.1, 6.0, 7.x, 8.x, or 10)

## Deployment model
MeTVe ships as a classic ASP.NET Web Site source package. It does not require dotnet, NuGet, or ASP.NET Core hosting. Deploy by copying the packaged folder contents to a web root or virtual directory.

## Deployment steps
1. Run build-legacy-release.cmd on Windows.
2. Copy release\MeTVe-0.1.0-alpha-legacy-web\ to the target machine.
3. Create an IIS Web Site or virtual directory that points to that folder.
4. Ensure the application runs under ASP.NET 4.x.
5. Grant write access to the site's App_Data folder so platform-state.json can be created and updated.
6. Browse to Default.aspx to initialize the platform.
7. Review ALPHA-TESTING.md and verify API persistence before using other features.

## Notes for Windows XP and Vista
- Internet Explorer 8 and older browsers may render the dashboard, but behavior must be tested; click-to-schedule is the fallback if drag-and-drop is unavailable.
- Use a separate supported media player for streams that the legacy browser cannot decode.
- Keep the site in classic Web Site mode rather than attempting modern build pipelines.
- Keep the test server isolated from the public internet.

## Alpha limitations
- Demo state is stored as JSON in App_Data, not SQL Server.
- Stream outputs and playout are simulations, not a production encoder or broadcast service.
- This source package has not yet been compiled or tested on each target Windows release.
