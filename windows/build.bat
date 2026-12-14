@echo off
setlocal enabledelayedexpansion
cd /d "%~dp0"

set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"

if not exist "%CSC%" (
    echo [ERROR] Could not find .NET Framework 4.x csc.exe.
    echo Please enable .NET Framework 4.x in Windows Features.
    pause
    exit /b 1
)

set "RES_ARGS=/resource:en.png,en.png /resource:kh.png,kh.png"
if exist dict.json (
    set "RES_ARGS=%RES_ARGS% /resource:dict.json,dict.json"
) else (
    echo [NOTE] dict.json not found beside build.bat.
    echo        Place dict.json next to KhmerIME.exe or in %%APPDATA%%\KhmerIME\dict.json
)

set "ICON_ARG="
if exist app.ico set "ICON_ARG=/win32icon:app.ico"

echo ==^> Building KhmerIME.exe...
"%CSC%" /nologo /target:winexe /optimize+ /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll %ICON_ARG% %RES_ARGS% /out:KhmerIME.exe Program.cs
if errorlevel 1 (
    echo [ERROR] Build failed.
    pause
    exit /b 1
)

echo [OK] Built KhmerIME.exe
echo %cmdcmdline% | find /i "/c" >nul && pause
exit /b 0
