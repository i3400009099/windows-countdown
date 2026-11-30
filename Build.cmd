@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo .NET Framework 4.8 is required.
  if /I not "%~1"=="/nopause" pause
  exit /b 1
)
"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /win32manifest:"source\app.manifest" /win32icon:"source\app.ico" /resource:"source\alarm.wav",CountdownTool.alarm.wav /out:"Countdown.exe" "source\Countdown.cs"
if errorlevel 1 (
  echo Build failed. Close Countdown.exe before rebuilding.
  if /I not "%~1"=="/nopause" pause
  exit /b 1
)
echo Build succeeded: Countdown.exe
if /I not "%~1"=="/nopause" pause
exit /b 0
