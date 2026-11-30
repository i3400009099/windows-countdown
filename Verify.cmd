@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo .NET Framework 4.x compiler was not found.
  if /I not "%~1"=="/nopause" pause
  exit /b 1
)
set "TESTEXE=%TEMP%\CountdownTests-%RANDOM%-%RANDOM%.exe"
"%CSC%" /nologo /target:exe /codepage:65001 /main:CounterTests /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /out:"%TESTEXE%" "source\Countdown.cs" "source\CounterTests.cs"
if errorlevel 1 (
  if /I not "%~1"=="/nopause" pause
  exit /b 1
)
"%TESTEXE%"
set "RESULT=%ERRORLEVEL%"
del "%TESTEXE%"
if /I not "%~1"=="/nopause" pause
exit /b %RESULT%
