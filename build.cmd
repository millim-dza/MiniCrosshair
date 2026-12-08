@echo off
setlocal
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" (
  echo [X] 找不到 C# 编译器，需要 .NET Framework 4.x
  exit /b 1
)
"%CSC%" /nologo /target:winexe /optimize+ /codepage:65001 ^
  /win32icon:app.ico /win32manifest:app.manifest ^
  /out:MiniCrosshair.exe ^
  /r:System.dll /r:System.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll ^
  Crosshair.cs
if errorlevel 1 (
  echo.
  echo [X] 编译失败
  exit /b 1
)
echo.
echo [OK] 已生成 MiniCrosshair.exe
endlocal
