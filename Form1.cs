using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace myTimerApp
{
    /// <summary>
    /// A flexible Pomodoro-style timer application with preset management, 
    /// loop playback notifications, and single-instance enforcement.
    /// </summary>
    public partial class Form1 : Form
    {
        #region Windows API Imports
        // Imports to handle bringing the existing application instance to the foreground
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        private const int SW_RESTORE = 9;
        #endregion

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

        private SoundPlayer soundPlayer = new SoundPlayer();

        public Form1()
        {
            CheckSingleInstance(); // Prevent multiple instances
            InitializeComponent();

            // Initialize UI and logic
            LoadPresets();
            UpdateUI();
            CheckLimits();
            SetupTrayIcon();
        }

        /// <summary>
        /// Checks if another instance of the app is running. 
        /// If found, brings it to front and closes this instance.
        /// </summary>
        private void CheckSingleInstance()
        {
            Process current = Process.GetCurrentProcess();
            Process[] processes = Process.GetProcessesByName(current.ProcessName);

            foreach (Process process in processes)
            {
                if (process.Id != current.Id)
                {
                    ShowWindow(process.MainWindowHandle, SW_RESTORE);
                    SetForegroundWindow(process.MainWindowHandle);
                    MessageBox.Show("App has already been started.", "Instance Active", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Environment.Exit(0);
                }
            }
        }

        private void LoadPresets()
        {
            // 
            List<TimerPreset> presets = new List<TimerPreset>
            {
                new TimerPreset { Name = "Pomodoro (Default)", SessionMinutes = 25, BreakMinutes = 5, TotalSets = 4 },
                new TimerPreset { Name = "Deep Work", SessionMinutes = 50, BreakMinutes = 10, TotalSets = 2 },
                new TimerPreset { Name = "Arts / Creative", SessionMinutes = 15, BreakMinutes = 5, TotalSets = 2 },
                new TimerPreset { Name = "Body Workout", SessionMinutes = 30, BreakMinutes = 10, TotalSets = 1 },
                new TimerPreset { Name = "Academic / Study", SessionMinutes = 60, BreakMinutes = 10, TotalSets = 1 },
                new TimerPreset { Name = "Reading", SessionMinutes = 20, BreakMinutes = 5, TotalSets = 1 },
                new TimerPreset { Name = "Quick Task", SessionMinutes = 15, BreakMinutes = 0, TotalSets = 1 }
            };

            if (cmbTimerPresets != null)
            {
                cmbTimerPresets.Items.Clear();
                foreach (var preset in presets)
                {
                    cmbTimerPresets.Items.Add(preset);
                }
                cmbTimerPresets.SelectedIndexChanged += CmbTimerPresets_SelectedIndexChanged;
            }
        }

        private void CmbTimerPresets_SelectedIndexChanged(object sender, EventArgs e)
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

        #region Button Event Handlers
        // Helper methods to adjust duration and set counts
        private void btnSessionPlus_Click(object sender, EventArgs e) { if (setSessionDuration < 120) setSessionDuration += 5; UpdateUI(); }
        private void btnSessionMinus_Click(object sender, EventArgs e) { if (setSessionDuration > 5) setSessionDuration -= 5; UpdateUI(); }
        private void btnBreakPlus_Click(object sender, EventArgs e) { if (setBreakDuration < 60) setBreakDuration += 5; UpdateUI(); }
        private void btnBreakMinus_Click(object sender, EventArgs e) { if (setBreakDuration > 0) setBreakDuration -= 5; UpdateUI(); }
        private void btnSetPlus_Click(object sender, EventArgs e) { if (setTotalSets < 10) setTotalSets++; UpdateUI(); }
        private void btnSetMinus_Click(object sender, EventArgs e) { if (setTotalSets > 1) setTotalSets--; UpdateUI(); }
        #endregion

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetTimerState();
        }

        private void ResetTimerState()
        {
            timer1.Stop();
            soundPlayer.Stop();
            isRunning = false;
            isBreak = false;
            currentSet = 1;
            secondsLeft = 0;

            // Reset UI elements
            lblTime.Text = $"{setSessionDuration:00}:00";
            lblStatus.Text = "READY";
            lblStatus.ForeColor = Color.Black;
            btnStartStop.Text = "START";
            btnStartStop.BackColor = Color.LightGreen;
            progressBar1.Value = 0;

            ToggleSettingsButtons(true);
            CheckLimits();
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                // Pause Logic
                timer1.Stop();
                isRunning = false;
                btnStartStop.Text = "CONTINUE";
                btnStartStop.BackColor = Color.LightBlue;
            }
            else
            {
                // Start/Resume Logic
                if (secondsLeft == 0)
                {
                    SetupNextPhase(); // Initialize time for new phase
                    timer1.Start();
                }
                else
                {
                    timer1.Start(); // Resume existing time
                }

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

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (secondsLeft > 0)
            {
                secondsLeft--;

                // Format time as MM:SS
                TimeSpan time = TimeSpan.FromSeconds(secondsLeft);
                lblTime.Text = time.ToString(@"mm\:ss");

                // Update Tray Icon text on hover
                if (notifyIcon1.Visible) notifyIcon1.Text = $"Set {currentSet}: {lblTime.Text}";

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
                HandlePhaseEnd();
            }
        }

        private void HandlePhaseEnd()
        {
            ShowApp(); // Force window to front
            PlaySoundLoop(isBreak);

            string msg = isBreak ? "Break is over, let's go!" : "Time for a break...";
            string title = isBreak ? "Back to Work!" : "Break Time!";

            // Blocking call: Code waits here until user clicks OK
            MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

            soundPlayer.Stop();
            PrepareNextStepData();
        }

        private void PrepareNextStepData()
        {
            // Transition Logic
            if (!isBreak)
            {
                // Session ended. Check if we skip break (0 min) or take break.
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
                // Break ended. Move to next set.
                isBreak = false;
                currentSet++;
            }

            // Check if all sets are complete
            if (currentSet > setTotalSets)
            {
                FinishWorkout();
                return;
            }

            // Prepare UI for the next manual start
            isRunning = false;
            btnStartStop.Text = "START NEXT";
            btnStartStop.BackColor = Color.LightGreen;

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
            SystemSounds.Asterisk.Play();
            MessageBox.Show("Congrats, the session is complete!", "Session Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetTimerState();
        }

        private void UpdateUI()
        {
            // 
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

        #region Tray Icon Logic
        private void SetupTrayIcon()
        {
            notifyIcon1.Visible = true;
            this.Resize += new EventHandler(Form1_Resize);

            // Ensure events are attached only once
            notifyIcon1.MouseDoubleClick -= new MouseEventHandler(notifyIcon1_MouseDoubleClick);
            notifyIcon1.MouseDoubleClick += new MouseEventHandler(notifyIcon1_MouseDoubleClick);

            showToolStripMenuItem.Click -= new EventHandler(showToolStripMenuItem_Click);
            showToolStripMenuItem.Click += new EventHandler(showToolStripMenuItem_Click);

            exitToolStripMenuItem.Click -= new EventHandler(exitToolStripMenuItem_Click);
            exitToolStripMenuItem.Click += new EventHandler(exitToolStripMenuItem_Click);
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
                this.Hide();
                notifyIcon1.Visible = true;
            }
        }

        private void notifyIcon1_MouseDoubleClick(object? sender, MouseEventArgs e) { ShowApp(); }

        private void showToolStripMenuItem_Click(object? sender, EventArgs e) { ShowApp(); }

        private void exitToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ShowApp()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
            notifyIcon1.Visible = true;
        }
        #endregion
    }

    /// <summary>
    /// Represents a configuration preset for the timer.
    /// </summary>
    public class TimerPreset
    {
        public string Name { get; set; }
        public int SessionMinutes { get; set; }
        public int BreakMinutes { get; set; }
        public int TotalSets { get; set; }
        public override string ToString() { return Name; }
    }
}