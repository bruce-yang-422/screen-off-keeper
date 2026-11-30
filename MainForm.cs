using System.Reflection;
using static ScreenOffKeeper.NativeMethods;

namespace ScreenOffKeeper;

public sealed class MainForm : Form
{
    // ==========================================
    // 狀態與邏輯參數
    // ==========================================
    private static readonly TimeSpan IdleThreshold = TimeSpan.FromMinutes(5);  // 閒置門檻
    private static readonly TimeSpan RetryCooldown = TimeSpan.FromMinutes(5);  // 抗通知補關間隔
    private const double IntentionalMoveThreshold = 300.0;                     // 滑鼠累積位移門檻 (px)
    private const uint JitterResetMs = 3000;                                   // 停止移動多久後清空累積位移

    private enum HintKind { Initial, Guarding, Stopped, AutoOff, ManualOff }

    private bool isGuarding;
    private bool hasStopped;
    private int countdownRemaining;          // 0 = 沒有在倒數
    private HintKind hintKind = HintKind.Initial;
    private DateTime hintTime;
    private DateTime lastTurnOffTime = DateTime.MinValue;

    private POINT lastCheckedCursor;
    private uint lastRawInputTick;
    private double accumulatedMouseDistance;
    private DateTime virtualIdleStartTime = DateTime.Now;

    // ==========================================
    // 配色
    // ==========================================
    private static readonly Color BgColor = Color.FromArgb(24, 26, 32);
    private static readonly Color PanelColor = Color.FromArgb(34, 38, 47);
    private static readonly Color TextPrimary = Color.FromArgb(240, 244, 248);
    private static readonly Color TextMuted = Color.FromArgb(156, 163, 175);
    private static readonly Color AccentBlue = Color.FromArgb(96, 165, 250);
    private static readonly Color Green = Color.FromArgb(16, 185, 129);
    private static readonly Color GreenText = Color.FromArgb(52, 211, 153);
    private static readonly Color Red = Color.FromArgb(239, 68, 68);
    private static readonly Color Blue = Color.FromArgb(59, 130, 246);
    private static readonly Color DisabledGray = Color.FromArgb(55, 65, 81);

    // ==========================================
    // UI 元件
    // ==========================================
    private readonly Label lblTitle;
    private readonly Label lblStatusBadge;
    private readonly Label lblTimerInfo;
    private readonly Label lblSubHint;
    private readonly Button btnLanguage;
    private readonly ContextMenuStrip languageMenu;
    private readonly Button btnStart;
    private readonly Button btnStop;
    private readonly Button btnSleepNow;
    private readonly System.Windows.Forms.Timer monitorTimer;

    /// <summary>每個控制項的字級與樣式；切換語言時只換字型家族。</summary>
    private readonly List<(Control Control, float Size, FontStyle Style)> fontSpecs = new();

    public MainForm()
    {
        SuspendLayout();

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(424, 330);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = BgColor;
        Icon = LoadAppIcon();
        RegisterFont(this, 10F, FontStyle.Regular);

        lblTitle = new Label
        {
            ForeColor = TextPrimary,
            Location = new Point(28, 20),
            AutoSize = true
        };
        RegisterFont(lblTitle, 14F, FontStyle.Bold);

        btnLanguage = new Button
        {
            Name = "btnLanguage",
            Location = new Point(286, 20),
            Size = new Size(108, 30),
            BackColor = PanelColor,
            ForeColor = TextMuted,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            TabStop = false
        };
        btnLanguage.FlatAppearance.BorderSize = 0;
        btnLanguage.FlatAppearance.MouseOverBackColor = DisabledGray;
        RegisterFont(btnLanguage, 9F, FontStyle.Regular);

        languageMenu = new ContextMenuStrip
        {
            Renderer = new ToolStripProfessionalRenderer(new DarkMenuColors()),
            BackColor = PanelColor,
            ForeColor = TextPrimary,
            ShowImageMargin = false,
            ShowCheckMargin = true
        };
        foreach (var lang in Localization.All)
        {
            var strings = Localization.For(lang);
            var item = new ToolStripMenuItem(strings.LanguageName)
            {
                Tag = lang,
                ForeColor = TextPrimary,
                // 每個選項都用自己語言的字型顯示
                Font = new Font(strings.FontFamily, 10F)
            };
            item.Click += (_, _) => Localization.SetLanguage(lang);
            languageMenu.Items.Add(item);
        }
        btnLanguage.Click += (_, _) =>
            languageMenu.Show(btnLanguage, new Point(btnLanguage.Width - languageMenu.Width, btnLanguage.Height));

        lblStatusBadge = new Label
        {
            ForeColor = TextMuted,
            Location = new Point(30, 62),
            AutoSize = true
        };
        RegisterFont(lblStatusBadge, 10.5F, FontStyle.Bold);

        var infoPanel = new Panel
        {
            Location = new Point(30, 94),
            Size = new Size(364, 92),
            BackColor = PanelColor
        };

        lblTimerInfo = new Label
        {
            ForeColor = AccentBlue,
            Location = new Point(16, 14),
            AutoSize = true
        };
        RegisterFont(lblTimerInfo, 11F, FontStyle.Bold);

        lblSubHint = new Label
        {
            ForeColor = TextMuted,
            Location = new Point(16, 46),
            AutoSize = true,
            MaximumSize = new Size(336, 0)
        };
        RegisterFont(lblSubHint, 9F, FontStyle.Regular);

        infoPanel.Controls.Add(lblTimerInfo);
        infoPanel.Controls.Add(lblSubHint);

        btnStart = CreateFlatButton("btnStart", new Point(30, 204), new Size(174, 48));
        btnStart.Click += (_, _) => StartGuardingMode();

        btnStop = CreateFlatButton("btnStop", new Point(220, 204), new Size(174, 48));
        btnStop.Click += (_, _) => StopGuardingMode();

        btnSleepNow = CreateFlatButton("btnSleepNow", new Point(30, 266), new Size(364, 46));
        btnSleepNow.BackColor = Blue;
        btnSleepNow.Click += BtnSleepNow_Click;

        Controls.Add(lblTitle);
        Controls.Add(btnLanguage);
        Controls.Add(lblStatusBadge);
        Controls.Add(infoPanel);
        Controls.Add(btnStart);
        Controls.Add(btnStop);
        Controls.Add(btnSleepNow);

        ApplyLanguage();

        ResumeLayout(false);
        PerformLayout();

        Localization.LanguageChanged += OnLanguageChanged;

        SyncInputBaseline();
        monitorTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        monitorTimer.Tick += MonitorTimer_Tick;
        monitorTimer.Start();
    }

    private Button CreateFlatButton(string name, Point location, Size size)
    {
        var btn = new Button
        {
            Name = name,
            Location = location,
            Size = size,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        btn.FlatAppearance.BorderSize = 0;
        RegisterFont(btn, 10F, FontStyle.Bold);
        return btn;
    }

    private void RegisterFont(Control control, float size, FontStyle style) =>
        fontSpecs.Add((control, size, style));

    private static Icon? LoadAppIcon()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.ico");
        return stream is null ? null : new Icon(stream);
    }

    // ==========================================
    // 多國語言
    // ==========================================
    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        SuspendLayout();
        ApplyLanguage();
        ResumeLayout(true);
    }

    /// <summary>依目前語言與狀態，重新套用所有文字與字型。</summary>
    private void ApplyLanguage()
    {
        var s = Localization.S;

        // 子控制項未設定字型時會沿用父視窗的 Font 物件，因此不在這裡釋放舊字型
        foreach (var (control, size, style) in fontSpecs)
            control.Font = new Font(s.FontFamily, size, style);

        Text = s.WindowTitle;
        lblTitle.Text = s.AppName;
        btnLanguage.Text = s.LanguageName + "  ▾";
        foreach (ToolStripMenuItem item in languageMenu.Items)
            item.Checked = (AppLanguage)item.Tag! == Localization.Current;

        btnStart.Text = s.BtnStart;
        btnStop.Text = s.BtnStop;
        UpdateSleepNowText();
        UpdateStatusUi();
        UpdateIdleLabel();
        UpdateHint();
    }

    private void UpdateStatusUi()
    {
        var s = Localization.S;
        if (isGuarding)
        {
            lblStatusBadge.Text = s.StatusGuarding;
            lblStatusBadge.ForeColor = GreenText;
            SetButton(btnStart, false, DisabledGray);
            SetButton(btnStop, true, Red);
        }
        else
        {
            lblStatusBadge.Text = hasStopped ? s.StatusStopped : s.StatusInitial;
            lblStatusBadge.ForeColor = TextMuted;
            SetButton(btnStart, true, Green);
            SetButton(btnStop, false, DisabledGray);
        }
    }

    private void UpdateIdleLabel()
    {
        var s = Localization.S;
        if (isGuarding)
        {
            TimeSpan idle = DateTime.Now - virtualIdleStartTime;
            if (idle < TimeSpan.Zero) idle = TimeSpan.Zero;
            lblTimerInfo.Text = string.Format(s.IdleTime, (int)idle.TotalMinutes, idle.Seconds);
        }
        else
        {
            lblTimerInfo.Text = hasStopped ? s.IdlePaused : string.Format(s.IdleTime, 0, 0);
        }
    }

    private void UpdateHint()
    {
        var s = Localization.S;
        string time = hintTime.ToString("HH:mm:ss");
        lblSubHint.Text = hintKind switch
        {
            HintKind.Guarding => s.HintGuarding,
            HintKind.Stopped => s.HintStopped,
            HintKind.AutoOff => string.Format(s.HintAutoOff, time),
            HintKind.ManualOff => string.Format(s.HintManualOff, time),
            _ => s.HintInitial
        };
    }

    private void SetHint(HintKind kind)
    {
        hintKind = kind;
        hintTime = DateTime.Now;
        UpdateHint();
    }

    private void UpdateSleepNowText()
    {
        var s = Localization.S;
        btnSleepNow.Text = countdownRemaining > 0
            ? string.Format(s.BtnCountdown, countdownRemaining)
            : s.BtnSleepNow;
    }

    private static void SetButton(Button btn, bool enabled, Color color)
    {
        btn.Enabled = enabled;
        btn.BackColor = color;
        btn.Cursor = enabled ? Cursors.Hand : Cursors.Default;
    }

    // ==========================================
    // 模式切換
    // ==========================================
    private async void BtnSleepNow_Click(object? sender, EventArgs e)
    {
        if (countdownRemaining > 0) return;
        if (!isGuarding) StartGuardingMode();

        btnSleepNow.Enabled = false;
        try
        {
            for (countdownRemaining = 3; countdownRemaining > 0; countdownRemaining--)
            {
                UpdateSleepNowText();
                await Task.Delay(1000);
                if (!isGuarding) return; // 倒數期間按了「停止守護」→ 取消
            }

            TurnOffMonitor(Handle);
            lastTurnOffTime = DateTime.Now;
            // 直接把虛擬閒置推進到門檻，讓抗喚醒補關機制立即接手
            virtualIdleStartTime = DateTime.Now - IdleThreshold;
            accumulatedMouseDistance = 0;
            SyncInputBaseline(); // 倒數期間放開滑鼠的動作不計入
            SetHint(HintKind.ManualOff);
        }
        finally
        {
            countdownRemaining = 0;
            UpdateSleepNowText();
            btnSleepNow.Enabled = true;
        }
    }

    private void StartGuardingMode()
    {
        isGuarding = true;
        virtualIdleStartTime = DateTime.Now;
        accumulatedMouseDistance = 0;
        lastTurnOffTime = DateTime.MinValue;
        SyncInputBaseline(); // 避免待機期間累積的輸入差異在第一次巡檢時被誤判

        SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED);

        UpdateStatusUi();
        UpdateIdleLabel();
        SetHint(HintKind.Guarding);
    }

    private void StopGuardingMode()
    {
        isGuarding = false;
        hasStopped = true;
        SetThreadExecutionState(ES_CONTINUOUS);

        UpdateStatusUi();
        UpdateIdleLabel();
        SetHint(HintKind.Stopped);
    }

    // ==========================================
    // 核心巡檢與防微震偵測
    // ==========================================
    private void MonitorTimer_Tick(object? sender, EventArgs e)
    {
        if (!isGuarding) return;

        uint currentRawTick = GetLastInputTick();
        GetCursorPos(out POINT currentCursor);

        if (currentRawTick != lastRawInputTick)
        {
            double dx = currentCursor.X - lastCheckedCursor.X;
            double dy = currentCursor.Y - lastCheckedCursor.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance == 0)
            {
                // 有輸入但游標沒動 → 鍵盤（或滑鼠點擊），視為有效操作
                ResetUserActivity();
            }
            else
            {
                accumulatedMouseDistance += distance;
                if (accumulatedMouseDistance >= IntentionalMoveThreshold)
                    ResetUserActivity();
            }

            lastRawInputTick = currentRawTick;
            lastCheckedCursor = currentCursor;
        }
        else if (unchecked((uint)Environment.TickCount - currentRawTick) > JitterResetMs)
        {
            // 超過 3 秒沒有新輸入 → 清空累積位移，過濾環境微震
            accumulatedMouseDistance = 0;
        }

        if (countdownRemaining > 0) return;

        UpdateIdleLabel();

        TimeSpan effectiveIdle = DateTime.Now - virtualIdleStartTime;
        if (effectiveIdle >= IdleThreshold && DateTime.Now - lastTurnOffTime >= RetryCooldown)
        {
            TurnOffMonitor(Handle);
            lastTurnOffTime = DateTime.Now;
            SetHint(HintKind.AutoOff);
        }
    }

    private void ResetUserActivity()
    {
        virtualIdleStartTime = DateTime.Now;
        accumulatedMouseDistance = 0;
        lastTurnOffTime = DateTime.MinValue;
    }

    private void SyncInputBaseline()
    {
        lastRawInputTick = GetLastInputTick();
        GetCursorPos(out lastCheckedCursor);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        monitorTimer.Stop();
        Localization.LanguageChanged -= OnLanguageChanged;
        SetThreadExecutionState(ES_CONTINUOUS);
        base.OnFormClosing(e);
    }

    /// <summary>語言選單的深色配色。</summary>
    private sealed class DarkMenuColors : ProfessionalColorTable
    {
        private static readonly Color Bg = Color.FromArgb(34, 38, 47);
        private static readonly Color Hover = Color.FromArgb(55, 65, 81);
        private static readonly Color Border = Color.FromArgb(75, 85, 99);

        public override Color ToolStripDropDownBackground => Bg;
        public override Color ImageMarginGradientBegin => Bg;
        public override Color ImageMarginGradientMiddle => Bg;
        public override Color ImageMarginGradientEnd => Bg;
        public override Color MenuBorder => Border;
        public override Color MenuItemBorder => Hover;
        public override Color MenuItemSelected => Hover;
        public override Color CheckBackground => Hover;
        public override Color CheckSelectedBackground => Hover;
        public override Color CheckPressedBackground => Hover;
    }
}
