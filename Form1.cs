using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myTimerApp
{
    /// <summary>
    /// A flexible Pomodoro-style timer application with preset management,
    /// (Sets - 1) break scheduling, daily study duration tracking,
    /// optional system tray minimization, loop playback notifications,
    /// and seamless single-instance window restoration.
    /// </summary>
    public partial class MyTimer : Form
    {
        // Windows API Imports to handle bringing the existing application instance to the foreground
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        private const int SW_RESTORE = 9;

        // --- Single Instance Synchronization ---
        private const string SingleInstanceEventName = "MyTimerApp_SingleInstance_WakeEvent";
        private EventWaitHandle? singleInstanceWakeEvent;
        private CancellationTokenSource? wakeListenerCts;

        // --- Configuration Defaults ---
        private int setSessionDuration = 25;
        private int setBreakDuration = 5;
        private int setTotalSets = 4;

        // --- State Variables ---
        private int secondsLeft;
        private int currentSet = 1;
        private bool isRunning = false;
        private bool isBreak = false; // False = Focus Session, True = Break
        private int totalSecondsCurrentPhase; // Used for progress bar calculation

        // --- Daily Study Tracking ---
        private int todayWorkedSeconds = 0;
        private DateTime lastTrackedDate = DateTime.Now.Date;
        private readonly string statsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "myTimerApp",
            "daily_study_stats.txt");

        private SoundPlayer soundPlayer = new SoundPlayer();

        public MyTimer()
        {
            CheckSingleInstance(); // Prevent multiple instances and wake existing instance silently
            InitializeComponent();

            // Initialize UI and logic
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;

            LoadDailyStats();
            LoadPresets();
            UpdateUI();
            UpdateDailyTotalUI();
            CheckLimits();
            SetupTrayIcon();
            ResetTimerState();
        }

        /// <summary>
        /// Checks if another instance of the app is running.
        /// If found, signals it to restore to the foreground (even from the system tray)
        /// and exits silently without showing a blocking warning dialog.
        /// </summary>
        private void CheckSingleInstance()
        {
            bool createdNew;
            singleInstanceWakeEvent = new EventWaitHandle(false, EventResetMode.AutoReset, SingleInstanceEventName, out createdNew);

            if (!createdNew)
            {
                // Signal the running primary instance to restore its window (works even if hidden in tray)
                singleInstanceWakeEvent.Set();

                // Fallback direct window restore if handle is visible in taskbar
                Process current = Process.GetCurrentProcess();
                Process[] processes = Process.GetProcessesByName(current.ProcessName);
                foreach (Process process in processes)
                {
                    if (process.Id != current.Id && process.MainWindowHandle != IntPtr.Zero)
                    {
                        ShowWindow(process.MainWindowHandle, SW_RESTORE);
                        SetForegroundWindow(process.MainWindowHandle);
                    }
                }

                Environment.Exit(0);
                return;
            }

            // Start background listener to restore the window when a second instance is launched
            wakeListenerCts = new CancellationTokenSource();
            CancellationToken token = wakeListenerCts.Token;
            Task.Run(() =>
            {
                while (!token.IsCancellationRequested)
                {
                    if (singleInstanceWakeEvent.WaitOne(500))
                    {
                        if (token.IsCancellationRequested) break;
                        if (this.IsHandleCreated && !this.IsDisposed)
                        {
                            this.BeginInvoke(new Action(ShowApp));
                        }
                    }
                }
            }, token);
        }

        // --- Tray Icon & Window Management Methods ---

        private void SetupTrayIcon()
        {
            notifyIcon1.Visible = true;
            this.Resize -= Form1_Resize;
            this.Resize += Form1_Resize;

            // Ensure events are attached only once
            notifyIcon1.MouseDoubleClick -= notifyIcon1_MouseDoubleClick;
            notifyIcon1.MouseDoubleClick += notifyIcon1_MouseDoubleClick;

            showToolStripMenuItem.Click -= showToolStripMenuItem_Click;
            showToolStripMenuItem.Click += showToolStripMenuItem_Click;

            exitToolStripMenuItem.Click -= exitToolStripMenuItem_Click;
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
        }

        private void ShowNotification(string title, string msg)
        {
            if (!notifyIcon1.Visible) notifyIcon1.Visible = true;
            notifyIcon1.ShowBalloonTip(5000, title, msg, ToolTipIcon.Info);
        }

        private void Form1_Resize(object? sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                // Only hide to system tray if the user checked "Minimize to System Tray" under Options
                if (minimizeToTrayToolStripMenuItem != null && minimizeToTrayToolStripMenuItem.Checked)
                {
                    this.Hide();
                    notifyIcon1.Visible = true;
                }
            }
        }

        private void notifyIcon1_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            ShowApp();
        }

        private void showToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            ShowApp();
        }

        private void exitToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            SaveDailyStats();
            Application.Exit();
        }

        private void ShowApp()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.BringToFront();
            this.Activate();
            SetForegroundWindow(this.Handle);
            notifyIcon1.Visible = true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveDailyStats();
            wakeListenerCts?.Cancel();
            singleInstanceWakeEvent?.Dispose();
            base.OnFormClosing(e);
        }

        // --- Daily Study Duration Persistence ---

        private void LoadDailyStats()
        {
            try
            {
                if (File.Exists(statsFilePath))
                {
                    string content = File.ReadAllText(statsFilePath).Trim();
                    string[] parts = content.Split('|');
                    if (parts.Length == 2 &&
                        DateTime.TryParse(parts[0], out DateTime savedDate) &&
                        int.TryParse(parts[1], out int savedSeconds))
                    {
                        if (savedDate.Date == DateTime.Now.Date)
                        {
                            lastTrackedDate = savedDate.Date;
                            todayWorkedSeconds = Math.Max(0, savedSeconds);
                            return;
                        }
                    }
                }
            }
            catch
            {
                // Ignore read errors and start fresh for today
            }

            lastTrackedDate = DateTime.Now.Date;
            todayWorkedSeconds = 0;
        }

        private void SaveDailyStats()
        {
            try
            {
                string? dir = Path.GetDirectoryName(statsFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                File.WriteAllText(statsFilePath, $"{lastTrackedDate:yyyy-MM-dd}|{todayWorkedSeconds}");
            }
            catch
            {
                // Ignore write errors
            }
        }

        private void CheckDayRollover()
        {
            if (DateTime.Now.Date != lastTrackedDate)
            {
                lastTrackedDate = DateTime.Now.Date;
                todayWorkedSeconds = 0;
                SaveDailyStats();
            }
        }

        private void UpdateDailyTotalUI()
        {
            CheckDayRollover();
            if (lblDailyTotal != null)
            {
                int hours = todayWorkedSeconds / 3600;
                int minutes = (todayWorkedSeconds % 3600) / 60;
                lblDailyTotal.Text = $"Today's Study Time: {hours:00}h {minutes:00}m";
            }
        }

        private void resetDailyStatsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show(
                "Are you sure you want to reset today's total study time?",
                "Reset Daily Study Time",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                todayWorkedSeconds = 0;
                lastTrackedDate = DateTime.Now.Date;
                SaveDailyStats();
                UpdateDailyTotalUI();
            }
        }

        // --- Presets & Settings ---

        private void LoadPresets()
        {
            // Structured presets covering classic Pomodoro plus 1h, 2h, 3h, and 4h blocks.
            // Note: With (TotalSets - 1) breaks, the final work session finishes immediately without a trailing break.
            List<TimerPreset> presets = new List<TimerPreset>
            {
                new TimerPreset { Name = "Pomodoro Classic (25 + 5) x 4 [~2h]", SessionMinutes = 25, BreakMinutes = 5, TotalSets = 4 },
                new TimerPreset { Name = "1 Hour Focus (60 + 10) x 1 [1h]", SessionMinutes = 60, BreakMinutes = 10, TotalSets = 1 },
                new TimerPreset { Name = "1 Hour Split (25 + 10) x 2 [1h]", SessionMinutes = 25, BreakMinutes = 10, TotalSets = 2 },
                new TimerPreset { Name = "2 Hours Deep Work (50 + 10) x 2 [2h]", SessionMinutes = 50, BreakMinutes = 10, TotalSets = 2 },
                new TimerPreset { Name = "3 Hours Study (75 + 15) x 2 [3h]", SessionMinutes = 75, BreakMinutes = 15, TotalSets = 2 },
                new TimerPreset { Name = "3 Hours Extended (60 + 10) x 3 [~3h]", SessionMinutes = 60, BreakMinutes = 10, TotalSets = 3 },
                new TimerPreset { Name = "4 Hours Marathon (90 + 30) x 2 [4h]", SessionMinutes = 90, BreakMinutes = 30, TotalSets = 2 },
                new TimerPreset { Name = "4 Hours Block (50 + 10) x 4 [4h]", SessionMinutes = 50, BreakMinutes = 10, TotalSets = 4 },
                new TimerPreset { Name = "Quick Task (15 + 0) x 1 [15m]", SessionMinutes = 15, BreakMinutes = 0, TotalSets = 1 }
            };

            if (cmbTimerPresets != null)
            {
                cmbTimerPresets.SelectedIndexChanged -= CmbTimerPresets_SelectedIndexChanged;
                cmbTimerPresets.Items.Clear();
                foreach (var preset in presets)
                {
                    cmbTimerPresets.Items.Add(preset);
                }
                cmbTimerPresets.SelectedIndexChanged += CmbTimerPresets_SelectedIndexChanged;
            }
        }

        private void CmbTimerPresets_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbTimerPresets.SelectedItem is TimerPreset selectedPreset)
            {
                setSessionDuration = selectedPreset.SessionMinutes;
                setBreakDuration = selectedPreset.BreakMinutes;
                setTotalSets = selectedPreset.TotalSets;

                UpdateUI();

                // Only reset state if the timer isn't currently running
                if (!isRunning)
                {
                    ResetTimerState();
                }
            }
        }

        private void UpdateTimerFromSettings()
        {
            UpdateUI();

            if (!isRunning)
            {
                ResetTimerState();
            }
        }

        private void btnSessionPlus_Click(object? sender, EventArgs e)
        {
            if (setSessionDuration < 120)
            {
                setSessionDuration += 5;
                if (cmbTimerPresets.SelectedIndex != -1) cmbTimerPresets.SelectedIndex = -1;
                UpdateTimerFromSettings();
            }
        }

        private void btnSessionMinus_Click(object? sender, EventArgs e)
        {
            if (setSessionDuration > 5)
            {
                setSessionDuration -= 5;
                if (cmbTimerPresets.SelectedIndex != -1) cmbTimerPresets.SelectedIndex = -1;
                UpdateTimerFromSettings();
            }
        }

        private void btnBreakPlus_Click(object? sender, EventArgs e)
        {
            if (setBreakDuration < 60)
            {
                setBreakDuration += 5;
                if (cmbTimerPresets.SelectedIndex != -1) cmbTimerPresets.SelectedIndex = -1;
                UpdateTimerFromSettings();
            }
        }

        private void btnBreakMinus_Click(object? sender, EventArgs e)
        {
            if (setBreakDuration > 0)
            {
                setBreakDuration -= 5;
                if (cmbTimerPresets.SelectedIndex != -1) cmbTimerPresets.SelectedIndex = -1;
                UpdateTimerFromSettings();
            }
        }

        private void btnSetPlus_Click(object? sender, EventArgs e)
        {
            if (setTotalSets < 10)
            {
                setTotalSets++;
                if (cmbTimerPresets.SelectedIndex != -1) cmbTimerPresets.SelectedIndex = -1;
                UpdateTimerFromSettings();
            }
        }

        private void btnSetMinus_Click(object? sender, EventArgs e)
        {
            if (setTotalSets > 1)
            {
                setTotalSets--;
                if (cmbTimerPresets.SelectedIndex != -1) cmbTimerPresets.SelectedIndex = -1;
                UpdateTimerFromSettings();
            }
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            SaveDailyStats();
            ResetTimerState();
        }

        private void ResetTimerState()
        {
            timer1.Stop();
            soundPlayer.Stop();

            isRunning = false;
            isBreak = false;
            currentSet = 1;
            secondsLeft = setSessionDuration * 60;
            totalSecondsCurrentPhase = secondsLeft;

            lblTime.Text = $"{setSessionDuration:00}:00";
            lblStatus.Text = "READY";
            lblStatus.ForeColor = Color.Black;

            btnStartStop.Text = "START";
            btnStartStop.BackColor = Color.LightGreen;
            progressBar1.Value = 0;

            ToggleSettingsButtons(true);
            CheckLimits();
        }

        private void btnStartStop_Click(object? sender, EventArgs e)
        {
            if (isRunning)
            {
                // Pause Logic
                timer1.Stop();
                isRunning = false;
                btnStartStop.Text = "CONTINUE";
                btnStartStop.BackColor = Color.LightBlue;
                SaveDailyStats();
            }
            else
            {
                // Start/Resume Logic
                if (secondsLeft == 0)
                {
                    SetupNextPhase(); // Initialize time for new phase
                }
                else if (lblStatus.Text == "READY" || lblStatus.Text.StartsWith("READY"))
                {
                    // Update status banner when starting a prepared phase
                    if (!isBreak)
                    {
                        lblStatus.Text = $"SESSION {currentSet} / {setTotalSets}";
                        lblStatus.ForeColor = Color.Green;
                        ShowNotification("Focus Time!", $"{currentSet}. Set started!");
                    }
                    else
                    {
                        lblStatus.Text = "BREAK TIME";
                        lblStatus.ForeColor = Color.OrangeRed;
                        ShowNotification("Break Time!", $"{setBreakDuration} minute break.");
                    }
                }

                timer1.Start();
                isRunning = true;
                btnStartStop.Text = "STOP";
                btnStartStop.BackColor = Color.Salmon;
                ToggleSettingsButtons(false); // Lock controls while running
            }
        }

        private void SetupNextPhase()
        {
            if (!isBreak)
            {
                // Setup Focus Session
                secondsLeft = setSessionDuration * 60;
                lblStatus.Text = $"SESSION {currentSet} / {setTotalSets}";
                lblStatus.ForeColor = Color.Green;
                ShowNotification("Focus Time!", $"{currentSet}. Set started!");
            }
            else
            {
                // Setup Break
                secondsLeft = setBreakDuration * 60;
                lblStatus.Text = "BREAK TIME";
                lblStatus.ForeColor = Color.OrangeRed;
                ShowNotification("Break Time!", $"{setBreakDuration} minute break.");
            }

            totalSecondsCurrentPhase = secondsLeft;
        }

        private void timer1_Tick(object? sender, EventArgs e)
        {
            if (secondsLeft > 0)
            {
                secondsLeft--;

                // Track daily study duration only during active Focus Sessions (!isBreak)
                if (!isBreak)
                {
                    CheckDayRollover();
                    todayWorkedSeconds++;
                    if (todayWorkedSeconds % 60 == 0 || secondsLeft == 0)
                    {
                        UpdateDailyTotalUI();
                        SaveDailyStats();
                    }
                }

                TimeSpan time = TimeSpan.FromSeconds(secondsLeft);
                lblTime.Text = $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";

                // Update Tray Icon text on hover
                if (notifyIcon1.Visible)
                {
                    string phaseTag = isBreak ? "Break" : $"Set {currentSet}/{setTotalSets}";
                    notifyIcon1.Text = $"{phaseTag}: {lblTime.Text}";
                }

                // Update Progress Bar
                if (totalSecondsCurrentPhase > 0)
                {
                    double percent = ((double)(totalSecondsCurrentPhase - secondsLeft) / totalSecondsCurrentPhase) * 100;
                    if (percent > 100) percent = 100;
                    progressBar1.Value = (int)percent;
                }
            }
            else
            {
                // Timer finished
                timer1.Stop();
                UpdateDailyTotalUI();
                SaveDailyStats();
                HandlePhaseEnd();
            }
        }

        /// <summary>
        /// Handles the end of a Focus Session or Break.
        /// Enforces the (TotalSets - 1) break rule: if the final Focus Session just ended,
        /// finishes the workout immediately instead of scheduling an unnecessary trailing break.
        /// </summary>
        private void HandlePhaseEnd()
        {
            // If the final focus session just finished, complete the workout directly (no trailing break)
            if (!isBreak && currentSet >= setTotalSets)
            {
                FinishWorkout();
                return;
            }

            ShowApp(); // Force window to front
            PlaySoundLoop(isBreak);

            string msg;
            string title;

            if (isBreak)
            {
                msg = "Break is over, let's go!";
                title = "Back to Work!";
            }
            else if (setBreakDuration == 0)
            {
                msg = $"Set {currentSet} is complete! Ready for Set {currentSet + 1}.";
                title = "Set Complete!";
            }
            else
            {
                msg = "Time for a break...";
                title = "Break Time!";
            }

            // Blocking call: Code waits here until user clicks OK
            MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

            soundPlayer.Stop();
            PrepareNextStepData();
        }

        /// <summary>
        /// Prepares the state and UI for the next phase.
        /// Break count is strictly (TotalSets - 1): breaks only occur between work sessions.
        /// </summary>
        private void PrepareNextStepData()
        {
            if (!isBreak)
            {
                // A Focus Session just ended.
                // If this was the last set, finish immediately without a break.
                if (currentSet >= setTotalSets)
                {
                    FinishWorkout();
                    return;
                }

                // Otherwise, there are still sets remaining (currentSet < setTotalSets).
                if (setBreakDuration == 0)
                {
                    currentSet++;
                    isBreak = false;
                }
                else
                {
                    isBreak = true;
                }
            }
            else
            {
                // A Break just ended. Move to the next Focus Session.
                isBreak = false;
                currentSet++;
            }

            // Safety check if all sets are complete
            if (currentSet > setTotalSets)
            {
                FinishWorkout();
                return;
            }

            // Prepare UI for the next manual start
            isRunning = false;
            btnStartStop.Text = "START NEXT";
            btnStartStop.BackColor = Color.LightGreen;
            progressBar1.Value = 0;

            if (isBreak)
            {
                lblStatus.Text = "READY : BREAK";
                lblStatus.ForeColor = Color.Orange;
                lblTime.Text = $"{setBreakDuration:00}:00";
                secondsLeft = setBreakDuration * 60;
            }
            else
            {
                lblStatus.Text = $"READY: SET {currentSet}";
                lblStatus.ForeColor = Color.DarkGreen;
                lblTime.Text = $"{setSessionDuration:00}:00";
                secondsLeft = setSessionDuration * 60;
            }
            totalSecondsCurrentPhase = secondsLeft;
        }

        private void PlaySoundLoop(bool breakEnded)
        {
            try
            {
                if (breakEnded)
                    soundPlayer.Stream = Properties.Resources.break_end;
                else
                    soundPlayer.Stream = Properties.Resources.session_end;

                soundPlayer.PlayLooping();
            }
            catch
            {
                // Fallback to system sound if resource is missing or error occurs
                SystemSounds.Hand.Play();
            }
        }

        private void FinishWorkout()
        {
            soundPlayer.Stop();
            lblStatus.Text = "ALL DONE!";
            lblStatus.ForeColor = Color.Blue;
            lblTime.Text = "OK";
            progressBar1.Value = 100;

            ShowApp();
            PlaySoundLoop(false);
            MessageBox.Show("Congrats, the session is complete!", "Session Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            soundPlayer.Stop();
            ResetTimerState();
        }

        private void UpdateUI()
        {
            if (lblSessionDuration != null) lblSessionDuration.Text = setSessionDuration.ToString();
            if (lblBreakDuration != null) lblBreakDuration.Text = setBreakDuration.ToString();
            if (lblSetCount != null) lblSetCount.Text = setTotalSets.ToString();
            CheckLimits();
        }

        private void CheckLimits()
        {
            if (btnSessionMinus == null) return;
            // Enable/Disable buttons based on constraints
            btnSessionMinus.Enabled = (setSessionDuration > 5);
            btnSessionPlus.Enabled = (setSessionDuration < 120);
            btnBreakMinus.Enabled = (setBreakDuration > 0);
            btnBreakPlus.Enabled = (setBreakDuration < 60);
            btnSetMinus.Enabled = (setTotalSets > 1);
            btnSetPlus.Enabled = (setTotalSets < 10);
        }

        private void ToggleSettingsButtons(bool enable)
        {
            if (groupBox1 != null) groupBox1.Visible = enable;
            if (groupBox2 != null) groupBox2.Visible = enable;
            if (groupBox3 != null) groupBox3.Visible = enable;
            if (cmbTimerPresets != null) cmbTimerPresets.Enabled = enable;
        }
    }

    /// <summary>
    /// Represents a configuration preset for the timer.
    /// </summary>
    public class TimerPreset
    {
        public string Name { get; set; } = string.Empty;
        public int SessionMinutes { get; set; }
        public int BreakMinutes { get; set; }
        public int TotalSets { get; set; }
        public override string ToString() { return Name; }
    }
}