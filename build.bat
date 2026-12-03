@echo off
rem 用系统自带 csc 编译焦点助手（无需 Visual Studio）
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe

"%CSC%" /nologo /target:winexe /out:"%~dp0ChuniFocusHelper.exe" ^
  /r:System.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll ^
  "%~dp0ChuniFocusHelper.cs"

if errorlevel 1 (
  echo BUILD FAILED
) else (
  echo BUILD OK - ChuniFocusHelper.exe
)
pause
