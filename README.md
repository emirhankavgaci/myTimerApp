# MyTimer — Smart Pomodoro & Study Timer (Windows Forms)

**MyTimer** is a lightweight, flexible desktop Pomodoro and study timer built with C# and .NET Windows Forms to help you manage your Focus Sessions and Breaks efficiently.

## Key Features & System Logic

### 1. Smart Break Cycle (`Total Sets - 1` Break Logic)
* Eliminates the common timer flaw of **triggering an unnecessary break after the final work session**.
* For $N$ focus sets, the application schedules strictly **$N - 1$ breaks** exclusively between work sessions:
  * **Example 1 (`60 min Focus | 1 Set | 10 min Break`):** Once the single 60-minute focus session ends, no break is triggered; the session completes immediately (`ALL DONE!`).
  * **Example 2 (`30 min Focus | 3 Sets | 5 min Break`):** Runs as `30m Focus -> 5m Break -> 30m Focus -> 5m Break -> 30m Focus -> Finish`, resulting in 2 breaks total.
* If the break duration is set to `0`, breaks are bypassed automatically and the timer prepares the next focus set directly.

### 2. Daily Total Study Time Tracking (`Today's Study Time`)
* Counts every elapsed second exclusively during active Focus Sessions (`!isBreak`); time spent on breaks is excluded from your daily study total.
* Displayed live on the main window in **`Today's Study Time: Xh YYm`** (Hours and Minutes) format.
* Persisted locally by date (`yyyy-MM-dd|totalSeconds`) in `%LocalAppData%\myTimerApp\daily_study_stats.txt`:
  * Closing and reopening the app on the same day preserves your accumulated study time.
  * Automatically resets to `00h 00m` when a new calendar day begins.
  * Can also be reset manually at any time via **Options -> Reset Today's Study Time**.

### 3. Optional System Tray Minimization
* Minimizing the window no longer forces the app to hide in the system tray by default.
* Controlled via **Options -> Minimize to System Tray** in the top-left menu bar (unchecked by default):
  * **Unchecked (Default):** Minimizing the app keeps it visible on the standard Windows Taskbar.
  * **Checked:** Minimizing hides the window from the Taskbar and places it in the Windows System Tray (notification area). Hovering over the tray icon displays the current set and remaining time; double-clicking the icon or selecting **Show** from its right-click menu restores the window.

### 4. Modern Single-Instance Window Restoration
* Launching the `.exe` or desktop shortcut while the application is already running no longer displays a blocking `"App has already been started"` warning dialog.
* Instead, using a named OS synchronization event (`EventWaitHandle`) alongside Windows API calls (`ShowWindow` / `SetForegroundWindow`), the running instance is automatically restored and brought to the foreground—even if it was minimized to the Taskbar or hidden in the System Tray.

### 5. Built-In Timer Presets (1, 2, 3, and 4-Hour Blocks)
Includes standard Pomodoro intervals and structured deep-work blocks:

| Preset Name | Focus (min) | Break (min) | Total Sets | Total Breaks (`Sets - 1`) | Approx. Total Duration |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **Pomodoro Classic (25 + 5) x 4** | 25 | 5 | 4 | 3 | ~2 Hours (115 min) |
| **1 Hour Focus (60 + 10) x 1** | 60 | 10 | 1 | 0 | 1 Hour (60 min) |
| **1 Hour Split (25 + 10) x 2** | 25 | 10 | 2 | 1 | 1 Hour (60 min) |
| **2 Hours Deep Work (50 + 10) x 2** | 50 | 10 | 2 | 1 | ~2 Hours (110 min) |
| **3 Hours Study (75 + 15) x 2** | 75 | 15 | 2 | 1 | ~3 Hours (165 min) |
| **3 Hours Extended (60 + 10) x 3** | 60 | 10 | 3 | 2 | ~3.5 Hours (200 min) |
| **4 Hours Marathon (90 + 30) x 2** | 90 | 30 | 2 | 1 | ~3.5 - 4 Hours (210 min) |
| **4 Hours Block (50 + 10) x 4** | 50 | 10 | 4 | 3 | ~4 Hours (230 min) |
| **Quick Task (15 + 0) x 1** | 15 | 0 | 1 | 0 | 15 Minutes |

### 6. Core Safeguards & Audio Notifications
* **Dynamic Control Locking (`ToggleSettingsButtons`):** While the timer is actively running (`STOP` state), the duration, break, and set adjustment buttons as well as the preset dropdown are hidden/disabled to prevent accidental state corruption.
* **Boundary Validation (`CheckLimits`):** Enforces safe bounds for Focus Duration (`5 - 120 min`), Break Duration (`0 - 60 min`), and Sets (`1 - 10`), automatically disabling the `+` or `-` buttons when a limit is reached.
* **Looping Audio Alerts (`PlaySoundLoop`) & Focus Pop-Up:** When a focus session or break ends, the window automatically comes to the front and plays a continuous audio alert until acknowledged (`OK`), with a built-in fallback to Windows system sounds (`SystemSounds`) if custom audio resources are missing.

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/<your-username>/myTimerApp.git
   ```
2. Open the `.sln` or `.csproj` file in **Visual Studio 2022** (or any IDE with the `.NET Desktop Development` workload installed).
3. Press `F5` or run `dotnet run` to build and launch the application.
