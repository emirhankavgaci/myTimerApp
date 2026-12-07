# MyTimer — Customizable Pomodoro, Study & Focus Timer (Windows Forms)

**MyTimer** (`myTimerApp`) is a desktop productivity and time-management application built with **C#** and **.NET Windows Forms**. It combines a high-visibility countdown interface with customizable Focus/Break intervals, intelligent `(Total Sets - 1)` break scheduling, persistent daily study time tracking, looping audio alerts, system tray integration, and single-instance window management.

## Overview

MyTimer is designed as a distraction-free, fixed-window (`FixedSingle`) desktop companion for studying, deep work, workouts, and timed tasks. Instead of forcing rigid intervals or auto-starting phases when you are away from your desk, MyTimer alerts you at the end of every phase, waits for your confirmation, and lets you either customize your own session parameters or pick from ready-made 1-hour to 4-hour templates.

## 1. Core Timer Engine & Interactive Controls

* **High-Visibility Countdown Display (`lblTime`):** Renders the remaining time in `MM:SS` format using a large `108pt` font, updated every second via a `1000ms` Windows Forms `Timer` (`timer1_Tick`).

* **Real-Time Progress Bar (`progressBar1`):** Continuously calculates and displays the completion percentage of the active Focus Session or Break:
  

  $$
  \text{Progress = (\%)} \frac{\text{Total Phase Seconds} - \text{Seconds Left}}{\text{Total Phase Seconds}}) \times 100
  $$

* **Multi-State Control Button (`btnStartStop`) & Color-Coded Status Banner (`lblStatus`):**

| Application State | Status Text (`lblStatus`) | Status Color | Action Button (`btnStartStop`) | Button Color | 
| ----- | ----- | ----- | ----- | ----- | 
| **Initial / Reset** | `READY` | Black | `START` | LightGreen | 
| **Active Focus Session** | `SESSION X / Y` | Green | `STOP` | Salmon | 
| **Active Break** | `BREAK TIME` | OrangeRed | `STOP` | Salmon | 
| **Paused** | *(Retains current phase)* | *(Unchanged)* | `CONTINUE` | LightBlue | 
| **Next Phase Ready (Break)** | `READY : BREAK` | Orange | `START NEXT` | LightGreen | 
| **Next Phase Ready (Focus)** | `READY: SET X` | DarkGreen | `START NEXT` | LightGreen | 
| **All Sets Completed** | `ALL DONE!` | Blue | *(Resets after confirmation)* | LightGreen | 

* **Pause & Resume Support:** Clicking `STOP` while a countdown is running pauses the timer at the exact second left and switches the button to `CONTINUE`.

* **Instant Reset (`btnReset`):** Stops the countdown and any active audio alert immediately, resets `currentSet` back to `1`, restores the full session duration on the display, zeroes out the progress bar, and unlocks all configuration controls.

## 2. Customizable Parameters & Safety Locks

* **Granular `+` / `-` Adjustment Controls:**

  * **Focus Duration (`DURATION` / `lblSessionDuration`):** Adjustable in **5-minute steps** from **5 to 120 minutes** (`btnSessionPlus` / `btnSessionMinus`).

  * **Set Count (`SETS` / `lblSetCount`):** Adjustable in **1-set steps** from **1 to 10 sets** (`btnSetPlus` / `btnSetMinus`).

  * **Break Duration (`BREAK` / `lblBreakDuration`):** Adjustable in **5-minute steps** from **0 to 60 minutes** (`btnBreakPlus` / `btnBreakMinus`).

* **Automatic Boundary Enforcement (`CheckLimits`):** Dynamically enables or disables the respective `+` and `-` buttons whenever a setting reaches its minimum or maximum allowed value (`5–120 min` for focus, `0–60 min` for break, `1–10` for sets).

* **Active-Timer Control Locking (`ToggleSettingsButtons`):** While a session or break is actively running, all `+`/`-` button groups (`groupBox1`, `groupBox2`, `groupBox3`) are hidden and the preset dropdown (`cmbTimerPresets`) is disabled to prevent accidental changes mid-countdown.

* **Automatic Preset Deselection:** Manually adjusting Duration, Break, or Sets with the `+`/`-` buttons automatically clears the active dropdown selection (`cmbTimerPresets.SelectedIndex = -1`) and applies your custom configuration.

## 3. Smart Phase Progression & Break Scheduling

* **`(Total Sets - 1)` Break Rule:** Breaks are scheduled strictly *between* focus sets—never after the final focus set. For $N$ sets, the timer executes $N$ focus sessions and $N - 1$ breaks:

  * **Single-Set Example (`60 min Focus | 1 Set | 10 min Break`):** Completes the workout (`ALL DONE!`) immediately after the 60-minute session finishes without triggering an unnecessary 10-minute break.

  * **Multi-Set Example (`30 min Focus | 3 Sets | 5 min Break`):** Runs `Set 1 (30m) -> Break 1 (5m) -> Set 2 (30m) -> Break 2 (5m) -> Set 3 (30m) -> Finish`.

* **Zero-Break Mode (`Break = 0 min`):** When the break duration is set to `0`, completing a focus session skips the break phase entirely, increments the set counter (`currentSet++`), and prepares the next focus set directly.

* **Manual Phase Handoff (`START NEXT`):** When a phase finishes and the user dismisses the alert dialog, the next phase is loaded and waits in the `START NEXT` state so the next countdown only begins when the user is ready.

## 4. Built-In Timer Presets

The **Default Timers** dropdown (`cmbTimerPresets`) provides instant access to classic Pomodoro intervals as well as 1-hour, 2-hour, 3-hour, and 4-hour study blocks via the `TimerPreset` model:

| Preset Name | Focus (min) | Break (min) | Total Sets | Total Breaks (`Sets - 1`) | Total Cycle Time | 
| ----- | ----- | ----- | ----- | ----- | ----- | 
| **Pomodoro Classic (25 + 5) x 4** | 25 | 5 | 4 | 3 | 115 min (\~2 Hours) | 
| **1 Hour Focus (60 + 10) x 1** | 60 | 10 | 1 | 0 | 60 min (1 Hour) | 
| **1 Hour Split (25 + 10) x 2** | 25 | 10 | 2 | 1 | 60 min (1 Hour) | 
| **2 Hours Deep Work (50 + 10) x 2** | 50 | 10 | 2 | 1 | 110 min (\~2 Hours) | 
| **3 Hours Study (75 + 15) x 2** | 75 | 15 | 2 | 1 | 165 min (\~3 Hours) | 
| **3 Hours Extended (60 + 10) x 3** | 60 | 10 | 3 | 2 | 200 min (\~3.5 Hours) | 
| **4 Hours Marathon (90 + 30) x 2** | 90 | 30 | 2 | 1 | 210 min (\~3.5 - 4 Hours) | 
| **4 Hours Block (50 + 10) x 4** | 50 | 10 | 4 | 3 | 230 min (\~4 Hours) | 
| **Quick Task (15 + 0) x 1** | 15 | 0 | 1 | 0 | 15 min | 

## 5. Audio Loop Alerts & Desktop Notifications

* **Looping Phase-End Audio (`PlaySoundLoop`):** Uses `System.Media.SoundPlayer` to loop distinct embedded audio streams (`Properties.Resources.session_end` when a focus session ends, and `Properties.Resources.break_end` when a break ends) continuously (`PlayLooping()`) until the user clicks `OK` on the popup dialog.

* **System Sound Fallback:** If custom `.wav` resources are missing or an audio stream error occurs, the app catches the exception gracefully and falls back to Windows system sounds (`SystemSounds.Hand.Play()`).

* **Foreground Popup & Modal Confirmation (`HandlePhaseEnd` & `FinishWorkout`):** Automatically restores and brings the window to the front (`ShowApp()`) when time expires, displaying a blocking `MessageBox` (`"Time for a break..."`, `"Break is over, let's go!"`, `"Set X is complete!"`, or `"Congrats, the session is complete!"`).

* **System Tray Balloon Tips (`ShowNotification`):** Emits a 5-second desktop balloon notification (`ToolTipIcon.Info`) via `notifyIcon1` whenever a focus set or break begins.

## 6. Daily Study Time Tracking & Persistence

* **Focus-Exclusive Tracking (`todayWorkedSeconds`):** Increments only during active Focus Sessions (`!isBreak`). Time spent in breaks or paused states is never added to your study total.

* **Live Summary Label (`lblDailyTotal`):** Displays your accumulated daily focus duration on the main screen in **`Today's Study Time: 00h 00m`** format.

* **Local File Persistence (`SaveDailyStats` / `LoadDailyStats`):**

  * Stores the current date and total focus seconds (`yyyy-MM-dd|totalSeconds`) in `%LocalAppData%\myTimerApp\daily_study_stats.txt`.

  * Automatically saves every minute during active focus sessions, when pausing/resetting, at the end of each phase, and when closing the window (`OnFormClosing`).

  * Automatically detects day rollovers (`CheckDayRollover`) and resets the counter to `00h 00m` on a new calendar day.

  * Includes a manual reset option under **Options -> Reset Today's Study Time** with a confirmation prompt.

## 7. System Tray Integration & Window Management

* **Optional Minimize-to-Tray (`Options -> Minimize to System Tray`):**

  * **Unchecked (Default):** Minimizing the window keeps MyTimer on the standard Windows Taskbar for quick access.

  * **Checked:** Minimizing hides the window from the Taskbar (`this.Hide()`) and docks it inside the Windows System Tray (`notifyIcon1`).

* **Interactive Tray Icon (`notifyIcon1` & `contextMenuStrip1`):**

  * **Live Hover Tooltip:** Hovering over the tray icon shows the active phase and remaining time (`Set 1/4: 24:15` or `Break: 04:30`).

  * **Restore & Exit:** Double-clicking the tray icon or clicking **Show** in the right-click context menu restores the window (`ShowApp()`); clicking **Exit** saves daily stats and closes the application.

* **Single-Instance Enforcement & Silent Window Restore (`CheckSingleInstance`):**

  * Prevents multiple copies of the timer from running simultaneously.

  * If the user launches the application while an instance is already open, a named synchronization event (`EventWaitHandle` `"MyTimerApp_SingleInstance_WakeEvent"`) and Win32 API calls (`ShowWindow` with `SW_RESTORE` and `SetForegroundWindow` via `user32.dll`) silently restore and bring the existing window to the front—even if it was hidden in the System Tray—without showing an error dialog.

## Project Structure

```
myTimerApp/
├── Form1.cs                      # Core timer logic, state machine, presets, daily stats, Win32 & tray handlers
├── Form1.Designer.cs             # Windows Forms UI layout, controls, MenuStrip, NotifyIcon, and event wiring
├── Program.cs                    # Application entry point
├── Properties/
│   ├── Resources.resx            # Embedded application icon and audio resources (session_end, break_end)
│   └── Resources.Designer.cs     # Strongly-typed resource wrapper
├── myTimerApp.csproj             # .NET Windows Forms project configuration
└── README.md                     # Project documentation

```

## Getting Started

1. Clone the repository:

   ```
   git clone https://github.com/<your-username>/myTimerApp.git
   
   ```

2. Open the solution (`.sln`) or project (`myTimerApp.csproj`) in **Visual Studio 2022** (with the **.NET Desktop Development** workload installed).

3. Build and run the project by pressing `F5`, or via the .NET CLI:

   ```
   dotnet run
   
   ```
