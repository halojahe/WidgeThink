@echo off
setlocal
set FW=C:\Windows\Microsoft.NET\Framework64\v4.0.30319
set CSC=%FW%\csc.exe
set WPF=%FW%\WPF

echo Building WidgeThink v1.0 (5 Independent Floating Glass Widgets)...

set ICON_ARG=
if exist "%~dp0widgethink.ico" (
  set ICON_ARG=/win32icon:"%~dp0widgethink.ico"
)

"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu %ICON_ARG% /out:"%~dp0WidgeThink.exe" ^
  /reference:"%WPF%\PresentationCore.dll" ^
  /reference:"%WPF%\PresentationFramework.dll" ^
  /reference:"%WPF%\WindowsBase.dll" ^
  /reference:"%FW%\System.Xaml.dll" ^
  /reference:"%FW%\System.Web.Extensions.dll" ^
  /reference:"%FW%\System.Windows.Forms.dll" ^
  /reference:"%FW%\System.Drawing.dll" ^
  "%~dp0src\App.cs" ^
  "%~dp0src\DataStore.cs" ^
  "%~dp0src\Win32Interop.cs" ^
  "%~dp0src\SnapEngine.cs" ^
  "%~dp0src\SnapGuideOverlay.cs" ^
  "%~dp0src\GlassWindowBase.cs" ^
  "%~dp0src\CalendarWidgetWindow.cs" ^
  "%~dp0src\TodoWidgetWindow.cs" ^
  "%~dp0src\NotesWidgetWindow.cs" ^
  "%~dp0src\PomodoroWidgetWindow.cs" ^
  "%~dp0src\DeadlineWidgetWindow.cs"

if errorlevel 1 (
  echo Build FAILED.
  exit /b 1
)

echo Build SUCCEEDED: WidgeThink.exe
endlocal
