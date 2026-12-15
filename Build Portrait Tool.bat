@echo off
title Build Portrait Tool
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" (
  echo Could not find the Windows C# compiler ^(csc.exe^). Send a screenshot of this message.
  pause
  exit /b
)

rem ---- Get the WebView2 parts (one time) ----
if not exist "Microsoft.Web.WebView2.WinForms.dll" (
  echo Downloading the Microsoft WebView2 parts ^(one time^)...
  powershell -NoProfile -ExecutionPolicy Bypass -Command ^
    "$ErrorActionPreference='Stop'; $t=Join-Path $env:TEMP 'wv2pkg_pt'; if(Test-Path $t){Remove-Item $t -Recurse -Force};" ^
    "New-Item -ItemType Directory $t | Out-Null; Invoke-WebRequest 'https://www.nuget.org/api/v2/package/Microsoft.Web.WebView2' -OutFile (Join-Path $t 'p.zip') -UseBasicParsing;" ^
    "Expand-Archive (Join-Path $t 'p.zip') (Join-Path $t 'x');" ^
    "$lib=Get-ChildItem (Join-Path $t 'x\lib') -Directory | Where-Object { $_.Name -like 'net4*' } | Sort-Object Name -Descending | Select-Object -First 1;" ^
    "Copy-Item (Join-Path $lib.FullName 'Microsoft.Web.WebView2.Core.dll') . -Force; Copy-Item (Join-Path $lib.FullName 'Microsoft.Web.WebView2.WinForms.dll') . -Force;" ^
    "Copy-Item (Join-Path $t 'x\runtimes\win-x64\native\WebView2Loader.dll') . -Force; Write-Host 'Got WebView2 parts.'"
  echo.
)
if not exist "Microsoft.Web.WebView2.WinForms.dll" (
  echo Could not download the WebView2 parts. Send a screenshot of the messages above.
  pause
  exit /b
)

if exist "Portrait Tool.exe" del "Portrait Tool.exe"
echo Building "Portrait Tool.exe" ...
"%CSC%" /nologo /target:winexe /platform:x64 /win32icon:PortraitTool.ico /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:Microsoft.Web.WebView2.Core.dll /reference:Microsoft.Web.WebView2.WinForms.dll /out:"Portrait Tool.exe" PortraitToolLauncher.cs
echo.
if not exist "Portrait Tool.exe" (
  echo Build did not finish. Send a screenshot of the messages above.
  echo.
  pause
  exit /b
)
echo Done! "Portrait Tool.exe" is in %~dp0
echo Keep it in this folder with portrait-tool.html and the three WebView2 .dll files.
echo.
choice /c YN /m "Put a Portrait Tool shortcut on your Desktop"
if errorlevel 2 goto end
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
  "$s=(New-Object -ComObject WScript.Shell).CreateShortcut([Environment]::GetFolderPath('Desktop')+'\Portrait Tool.lnk');" ^
  "$s.TargetPath='%~dp0Portrait Tool.exe'; $s.WorkingDirectory='%~dp0'; $s.IconLocation='%~dp0Portrait Tool.exe,0'; $s.Save(); Write-Host 'Shortcut added to your Desktop.'"
:end
echo.
pause
