# WidgeThink v1.0

Ultra-lightweight **Windows 11 Desktop Widget Suite** inspired by macOS Sonoma/Sequoia Glassmorphism — built natively in **C# / WPF** (no Electron, no Python/Node install required). All 5 independent floating widgets run inside **a single ~105 KB executable**.

![WidgeThink Logo](WidgeThink%20Logo.png)

## 5 Independent Widgets
1. **To-Do List** (`288×256 px`) — All-time task list with quick add (`Enter` / `+`), status filters (`Semua` / `Aktif` / `Selesai`), smooth **drag-to-reorder** (`⋮`), and color-coded **Urgency Levels** (`High` `#FF453A`, `Medium` `#FF9F0A`, `Low` `#32D74B`).
2. **Calendar + Agenda** (`348×256 px`) — Compact 2-column monthly calendar with today highlight, event indicator dots, and per-day agenda/reminders (add, edit, delete with time & title).
3. **Pomodoro Focus Timer** (`248×160 px`) — Minimal Apple Watch-style circular progress ring with `25m` / `5m` / `15m` presets, custom duration, Play/Pause, Reset, and a gentle synthesized completion chime (no external MP3 needed).
4. **Quick Notes** (`288×204 px`) — Clean freeform scratchpad with real-time auto-save to `data\widget_data.json` and `data\notes.txt`.
5. **Deadline Tracker** (`272×208 px`) — Countdown badges (`H-14`, `H-6`, `Besok`, `Hari Ini`) with progressive urgency colors and inline add/edit/delete.

## Key Features
- **Magnetic Grid Snapping (`16px`) & Anti-Overlap**: Drag any widget by its header to snap smoothly to the virtual grid, safe screen edges, or adjacent widgets (`12px` gap) with live alignment guides and collision avoidance.
- **Grid-Snapped Resize**: Subtle bottom-right resize handle appears on hover, snaps to `16px` multiples with min/max bounds, respects anti-overlap, and persists dimensions per widget.
- **Theme Switcher (`Light` / `Dark` / `System`)**: Real-time macOS-style frosted glassmorphism for both light and dark wallpapers, with automatic Windows `AppsUseLightTheme` detection in `System` mode.
- **Full System Tray Control**: Right-click the WidgeThink tray icon to:
  - Toggle each of the 5 widgets independently under **`Widgets`**
  - Switch **`Theme`** (`Light` / `Dark` / `System`)
  - **`Show / Hide All`**, **`Reset Positions`**, **`Reset Sizes`**
  - Toggle **`Run on Windows Startup`**
  - **`Open Data Folder`** and **`Quit / Exit`**
- **Auto-Save Everything**: Tasks, order, urgency levels, calendar events, deadlines, Pomodoro settings, notes, theme choice, visibility, positions, and sizes are automatically saved to `data\widget_data.json`.

## Build & Run
No external SDK or package manager required — uses Windows' built-in .NET Framework `csc.exe`.

```bat
build.bat
```
This compiles **`WidgeThink.exe`** with the embedded **`widgethink.ico`** icon. Double-click **`WidgeThink.exe`** to launch.

## Project Structure
```text
├── build.bat                 # Zero-dependency build script (csc.exe)
├── widgethink.ico            # Multi-size application & tray icon
├── WidgeThink Logo.png       # Source logo
├── .gitignore                # Excludes personal data/ and build artifacts
└── src/
    ├── App.cs                # Entry point, tray menu, theme sync
    ├── DataStore.cs          # Atomic JSON + notes.txt persistence
    ├── Win32Interop.cs       # Tool-window, Z-order, startup, system theme
    ├── SnapEngine.cs         # Magnetic grid, resize snap & anti-overlap
    ├── SnapGuideOverlay.cs   # Live click-through alignment guides
    ├── GlassWindowBase.cs    # Theme tokens, glass card, drag & resize host
    ├── CalendarWidgetWindow.cs
    ├── TodoWidgetWindow.cs
    ├── NotesWidgetWindow.cs
    ├── PomodoroWidgetWindow.cs
    └── DeadlineWidgetWindow.cs
```
