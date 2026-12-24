@echo off
setlocal

set ROOT=%~dp0
set RELEASE_ROOT=%ROOT%release
set PACKAGE_NAME=MeTVe-0.1.0-alpha.1-legacy-web
set PACKAGE_DIR=%RELEASE_ROOT%\%PACKAGE_NAME%

echo Staging %PACKAGE_NAME%

if not exist "%RELEASE_ROOT%" mkdir "%RELEASE_ROOT%"
if exist "%PACKAGE_DIR%" rmdir /S /Q "%PACKAGE_DIR%"

mkdir "%PACKAGE_DIR%"
mkdir "%PACKAGE_DIR%\Api"
mkdir "%PACKAGE_DIR%\App_Code"
mkdir "%PACKAGE_DIR%\App_Data"
mkdir "%PACKAGE_DIR%\Content"
mkdir "%PACKAGE_DIR%\Scripts"

copy "%ROOT%Default.aspx" "%PACKAGE_DIR%\" >nul
copy "%ROOT%Viewer.aspx" "%PACKAGE_DIR%\" >nul
copy "%ROOT%Global.asax" "%PACKAGE_DIR%\" >nul
copy "%ROOT%Web.config" "%PACKAGE_DIR%\" >nul
copy "%ROOT%README.md" "%PACKAGE_DIR%\" >nul
copy "%ROOT%ALPHA-RELEASE-NOTES.md" "%PACKAGE_DIR%\" >nul
copy "%ROOT%LEGACY-DEPLOYMENT.md" "%PACKAGE_DIR%\" >nul
copy "%ROOT%VERSION.txt" "%PACKAGE_DIR%\" >nul

xcopy "%ROOT%Api\*" "%PACKAGE_DIR%\Api\" /E /I /Y >nul
xcopy "%ROOT%App_Code\*" "%PACKAGE_DIR%\App_Code\" /E /I /Y >nul
xcopy "%ROOT%Content\*" "%PACKAGE_DIR%\Content\" /E /I /Y >nul
xcopy "%ROOT%Scripts\*" "%PACKAGE_DIR%\Scripts\" /E /I /Y >nul

if errorlevel 1 goto failed

echo.
echo MeTVe alpha source package staged at:
echo %PACKAGE_DIR%
echo.
echo Deploy as a classic ASP.NET Web Site. Review ALPHA-RELEASE-NOTES.md first.
goto done

:failed
echo ERROR: One or more package copy operations failed.
exit /b 1

:done
endlocal
