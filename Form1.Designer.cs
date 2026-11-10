namespace myTimerApp
{
    partial class MyTimer
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyTimer));
            menuStrip1 = new MenuStrip();
            optionsToolStripMenuItem = new ToolStripMenuItem();
            minimizeToTrayToolStripMenuItem = new ToolStripMenuItem();
            resetDailyStatsToolStripMenuItem = new ToolStripMenuItem();
            btnSessionPlus = new Button();
            btnSessionMinus = new Button();
            groupBox1 = new GroupBox();
            progressBar1 = new ProgressBar();
            lblTime = new Label();
            lblStatus = new Label();
            lblDailyTotal = new Label();
            lblSessionDuration = new Label();
            lblSetCount = new Label();
            lblBreakDuration = new Label();
            groupBox2 = new GroupBox();
            btnSetPlus = new Button();
            btnSetMinus = new Button();
            btnStartStop = new Button();
            btnReset = new Button();
            notifyIcon1 = new NotifyIcon(components);
            contextMenuStrip1 = new ContextMenuStrip(components);
            showToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            timer1 = new System.Windows.Forms.Timer(components);
            lblDurationText = new Label();
            lblSetsText = new Label();
            lblBreakText = new Label();
            btnBreakMinus = new Button();
            btnBreakPlus = new Button();
            groupBox3 = new GroupBox();
            cmbTimerPresets = new ComboBox();
            lblDefText = new Label();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.ControlLight;
            menuStrip1.Items.AddRange(new ToolStripItem[] { optionsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(1175, 28);
            menuStrip1.TabIndex = 19;
            menuStrip1.Text = "menuStrip1";
            // 
            // optionsToolStripMenuItem
            // 
            optionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { minimizeToTrayToolStripMenuItem, resetDailyStatsToolStripMenuItem });
            optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            optionsToolStripMenuItem.Size = new Size(73, 24);
            optionsToolStripMenuItem.Text = "Options";
            // 
            // minimizeToTrayToolStripMenuItem
            // 
            minimizeToTrayToolStripMenuItem.CheckOnClick = true;
            minimizeToTrayToolStripMenuItem.Name = "minimizeToTrayToolStripMenuItem";
            minimizeToTrayToolStripMenuItem.Size = new Size(245, 24);
            minimizeToTrayToolStripMenuItem.Text = "Minimize to System Tray";
            // 
            // resetDailyStatsToolStripMenuItem
            // 
            resetDailyStatsToolStripMenuItem.Name = "resetDailyStatsToolStripMenuItem";
            resetDailyStatsToolStripMenuItem.Size = new Size(245, 24);
            resetDailyStatsToolStripMenuItem.Text = "Reset Today's Study Time";
            resetDailyStatsToolStripMenuItem.Click += resetDailyStatsToolStripMenuItem_Click;
            // 
            // btnSessionPlus
            // 
            btnSessionPlus.BackColor = SystemColors.ButtonHighlight;
            btnSessionPlus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSessionPlus.Location = new Point(7, 24);
            btnSessionPlus.Margin = new Padding(3, 4, 3, 4);
            btnSessionPlus.Name = "btnSessionPlus";
            btnSessionPlus.Size = new Size(86, 47);
            btnSessionPlus.TabIndex = 0;
            btnSessionPlus.Text = "+";
            btnSessionPlus.UseVisualStyleBackColor = false;
            btnSessionPlus.Click += btnSessionPlus_Click;
            // 
            // btnSessionMinus
            // 
            btnSessionMinus.BackColor = SystemColors.ButtonHighlight;
            btnSessionMinus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSessionMinus.Location = new Point(7, 91);
            btnSessionMinus.Margin = new Padding(3, 4, 3, 4);
            btnSessionMinus.Name = "btnSessionMinus";
            btnSessionMinus.Size = new Size(86, 48);
            btnSessionMinus.TabIndex = 1;
            btnSessionMinus.Text = "-";
            btnSessionMinus.UseVisualStyleBackColor = false;
            btnSessionMinus.Click += btnSessionMinus_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSessionPlus);
            groupBox1.Controls.Add(btnSessionMinus);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Location = new Point(937, 55);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(99, 151);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            // 
            // progressBar1
            // 
            progressBar1.BackColor = SystemColors.Window;
            progressBar1.Location = new Point(90, 418);
            progressBar1.Margin = new Padding(3, 4, 3, 4);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(426, 45);
            progressBar1.Style = ProgressBarStyle.Continuous;
            progressBar1.TabIndex = 3;
            // 
            // lblTime
            // 
            lblTime.Font = new Font("STFangsong", 108F);
            lblTime.Location = new Point(65, 127);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(450, 189);
            lblTime.TabIndex = 4;
            lblTime.Text = "25:00";
            lblTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Variable Small Semilig", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStatus.Location = new Point(90, 366);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(91, 32);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "READY";
            // 
            // lblDailyTotal
            // 
            lblDailyTotal.AutoSize = true;
            lblDailyTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDailyTotal.ForeColor = Color.DarkSlateBlue;
            lblDailyTotal.Location = new Point(263, 92);
            lblDailyTotal.Name = "lblDailyTotal";
            lblDailyTotal.Size = new Size(215, 20);
            lblDailyTotal.TabIndex = 20;
            lblDailyTotal.Text = "Today's Study Time: 00h 00m";
            // 
            // lblSessionDuration
            // 
            lblSessionDuration.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSessionDuration.Location = new Point(716, 84);
            lblSessionDuration.Name = "lblSessionDuration";
            lblSessionDuration.Size = new Size(166, 101);
            lblSessionDuration.TabIndex = 6;
            lblSessionDuration.Text = "25";
            lblSessionDuration.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSetCount
            // 
            lblSetCount.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSetCount.Location = new Point(775, 277);
            lblSetCount.Name = "lblSetCount";
            lblSetCount.Size = new Size(107, 101);
            lblSetCount.TabIndex = 7;
            lblSetCount.Text = "4";
            lblSetCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBreakDuration
            // 
            lblBreakDuration.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblBreakDuration.Location = new Point(716, 470);
            lblBreakDuration.Name = "lblBreakDuration";
            lblBreakDuration.Size = new Size(166, 101);
            lblBreakDuration.TabIndex = 10;
            lblBreakDuration.Text = "5";
            lblBreakDuration.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.InactiveCaption;
            groupBox2.Controls.Add(btnSetPlus);
            groupBox2.Controls.Add(btnSetMinus);
            groupBox2.FlatStyle = FlatStyle.Flat;
            groupBox2.ForeColor = Color.Cornsilk;
            groupBox2.Location = new Point(937, 253);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(99, 151);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            // 
            // btnSetPlus
            // 
            btnSetPlus.BackColor = SystemColors.ButtonHighlight;
            btnSetPlus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSetPlus.ForeColor = SystemColors.Desktop;
            btnSetPlus.Location = new Point(7, 24);
            btnSetPlus.Margin = new Padding(3, 4, 3, 4);
            btnSetPlus.Name = "btnSetPlus";
            btnSetPlus.Size = new Size(86, 47);
            btnSetPlus.TabIndex = 0;
            btnSetPlus.Text = "+";
            btnSetPlus.UseVisualStyleBackColor = false;
            btnSetPlus.Click += btnSetPlus_Click;
            // 
            // btnSetMinus
            // 
            btnSetMinus.BackColor = SystemColors.ButtonHighlight;
            btnSetMinus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSetMinus.ForeColor = SystemColors.ControlText;
            btnSetMinus.Location = new Point(7, 91);
            btnSetMinus.Margin = new Padding(3, 4, 3, 4);
            btnSetMinus.Name = "btnSetMinus";
            btnSetMinus.Size = new Size(86, 48);
            btnSetMinus.TabIndex = 1;
            btnSetMinus.Text = "-";
            btnSetMinus.UseVisualStyleBackColor = false;
            btnSetMinus.Click += btnSetMinus_Click;
            // 
            // btnStartStop
            // 
            btnStartStop.BackColor = Color.LightGreen;
            btnStartStop.BackgroundImageLayout = ImageLayout.None;
            btnStartStop.FlatAppearance.BorderColor = Color.Black;
            btnStartStop.FlatAppearance.BorderSize = 2;
            btnStartStop.FlatStyle = FlatStyle.Flat;
            btnStartStop.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold);
            btnStartStop.ForeColor = SystemColors.ControlText;
            btnStartStop.Location = new Point(579, 382);
            btnStartStop.Margin = new Padding(3, 4, 3, 4);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(110, 56);
            btnStartStop.TabIndex = 12;
            btnStartStop.Text = "START";
            btnStartStop.UseVisualStyleBackColor = false;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = SystemColors.ControlLight;
            btnReset.BackgroundImageLayout = ImageLayout.None;
            btnReset.FlatAppearance.BorderSize = 2;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold);
            btnReset.ForeColor = SystemColors.ControlText;
            btnReset.Location = new Point(579, 446);
            btnReset.Margin = new Padding(3, 4, 3, 4);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(110, 56);
            btnReset.TabIndex = 13;
            btnReset.Text = "RESET";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.ContextMenuStrip = contextMenuStrip1;
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "myTimerApp";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { showToolStripMenuItem, exitToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(115, 52);
            // 
            // showToolStripMenuItem
            // 
            showToolStripMenuItem.Name = "showToolStripMenuItem";
            showToolStripMenuItem.Size = new Size(114, 24);
            showToolStripMenuItem.Text = "Show";
            showToolStripMenuItem.Click += showToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(114, 24);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // lblDurationText
            // 
            lblDurationText.AutoSize = true;
            lblDurationText.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDurationText.Location = new Point(789, 55);
            lblDurationText.Name = "lblDurationText";
            lblDurationText.Size = new Size(75, 17);
            lblDurationText.TabIndex = 14;
            lblDurationText.Text = "DURATION";
            lblDurationText.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSetsText
            // 
            lblSetsText.AutoSize = true;
            lblSetsText.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblSetsText.Location = new Point(827, 253);
            lblSetsText.Name = "lblSetsText";
            lblSetsText.Size = new Size(37, 17);
            lblSetsText.TabIndex = 15;
            lblSetsText.Text = "SETS";
            lblSetsText.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBreakText
            // 
            lblBreakText.AutoSize = true;
            lblBreakText.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblBreakText.Location = new Point(816, 446);
            lblBreakText.Name = "lblBreakText";
            lblBreakText.Size = new Size(48, 17);
            lblBreakText.TabIndex = 16;
            lblBreakText.Text = "BREAK";
            lblBreakText.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnBreakMinus
            // 
            btnBreakMinus.BackColor = SystemColors.ButtonHighlight;
            btnBreakMinus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnBreakMinus.Location = new Point(7, 91);
            btnBreakMinus.Margin = new Padding(3, 4, 3, 4);
            btnBreakMinus.Name = "btnBreakMinus";
            btnBreakMinus.Size = new Size(86, 48);
            btnBreakMinus.TabIndex = 1;
            btnBreakMinus.Text = "-";
            btnBreakMinus.UseVisualStyleBackColor = false;
            btnBreakMinus.Click += btnBreakMinus_Click;
            // 
            // btnBreakPlus
            // 
            btnBreakPlus.BackColor = SystemColors.ButtonHighlight;
            btnBreakPlus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnBreakPlus.Location = new Point(7, 24);
            btnBreakPlus.Margin = new Padding(3, 4, 3, 4);
            btnBreakPlus.Name = "btnBreakPlus";
            btnBreakPlus.Size = new Size(86, 47);
            btnBreakPlus.TabIndex = 0;
            btnBreakPlus.Text = "+";
            btnBreakPlus.UseVisualStyleBackColor = false;
            btnBreakPlus.Click += btnBreakPlus_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnBreakPlus);
            groupBox3.Controls.Add(btnBreakMinus);
            groupBox3.FlatStyle = FlatStyle.Flat;
            groupBox3.Location = new Point(937, 446);
            groupBox3.Margin = new Padding(3, 4, 3, 4);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 4, 3, 4);
            groupBox3.Size = new Size(99, 151);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            // 
            // cmbTimerPresets
            // 
            cmbTimerPresets.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTimerPresets.FormattingEnabled = true;
            cmbTimerPresets.Location = new Point(90, 537);
            cmbTimerPresets.Margin = new Padding(3, 4, 3, 4);
            cmbTimerPresets.MaxDropDownItems = 10;
            cmbTimerPresets.Name = "cmbTimerPresets";
            cmbTimerPresets.Size = new Size(425, 28);
            cmbTimerPresets.TabIndex = 17;
            // 
            // lblDefText
            // 
            lblDefText.AutoSize = true;
            lblDefText.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDefText.Location = new Point(90, 500);
            lblDefText.Name = "lblDefText";
            lblDefText.Size = new Size(108, 17);
            lblDefText.TabIndex = 18;
            lblDefText.Text = "Default Timers :";
            // 
            // MyTimer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(1175, 649);
            Controls.Add(menuStrip1);
            Controls.Add(lblDailyTotal);
            Controls.Add(lblDefText);
            Controls.Add(cmbTimerPresets);
            Controls.Add(lblBreakText);
            Controls.Add(lblSetsText);
            Controls.Add(lblDurationText);
            Controls.Add(btnReset);
            Controls.Add(btnStartStop);
            Controls.Add(groupBox2);
            Controls.Add(lblBreakDuration);
            Controls.Add(groupBox3);
            Controls.Add(lblSetCount);
            Controls.Add(lblSessionDuration);
            Controls.Add(lblStatus);
            Controls.Add(lblTime);
            Controls.Add(progressBar1);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "MyTimer";
            Text = "MyTimer";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            contextMenuStrip1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem optionsToolStripMenuItem;
        private ToolStripMenuItem minimizeToTrayToolStripMenuItem;
        private ToolStripMenuItem resetDailyStatsToolStripMenuItem;
        private Button btnSessionPlus;
        private Button btnSessionMinus;
        private GroupBox groupBox1;
        private ProgressBar progressBar1;
        private Label lblTime;
        private Label lblStatus;
        private Label lblDailyTotal;
        private Label lblSessionDuration;
        private Label lblSetCount;
        private Label lblBreakDuration;
        private GroupBox groupBox2;
        private Button btnSetPlus;
        private Button btnSetMinus;
        private Button btnStartStop;
        private Button btnReset;
        private NotifyIcon notifyIcon1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem showToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;
        private Label lblDurationText;
        private Label lblSetsText;
        private Label lblBreakText;
        private Button btnBreakMinus;
        private Button btnBreakPlus;
        private GroupBox groupBox3;
        private ComboBox cmbTimerPresets;
        private Label lblDefText;
    }
}