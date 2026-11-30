# 專案概念開發企劃書：智慧螢幕關閉守護程式 (ScreenOffKeeper UI)

## 1. 專案背景與痛點分析

在長時間進行檔案下載、程式編譯、AI 運算或背景掛機時，使用者需要讓**電腦主機維持全速運作（不進入睡眠或休眠狀態）**，同時希望**顯示器能徹底關閉**以達到省電、延長螢幕面板壽命與減少夜間睡眠光害的目的。

然而，單純依賴 Windows 內建電源管理或一次性指令，常面臨以下四大核心痛點：

1. **背景程式阻擋關閉**：影音網頁、通訊軟體或下載工具會呼叫系統 API 阻擋螢幕進入省電模式，導致螢幕無法自動熄滅。
2. **通知與背景排程意外喚醒**：系統通知（如 LINE 訊息）、Windows 更新排程常將已關閉的螢幕重新點亮並維持恆亮。
3. **高靈敏度滑鼠微震誤判**：電競滑鼠因桌面微幅震動產生 $1 \sim 2\text{ px}$ 位移，便被系統判定為「正在使用電腦」，導致閒置倒數不斷歸零。
4. **缺乏直覺的日夜切換與即時控制**：睡前與白天的使用需求不同，需要一鍵開啟/關閉守護模式，以及「不需等待 5 分鐘、立即關閉螢幕」的快捷操作。

---

## 2. 專案目標與核心功能設計

本工具採用 **C# (.NET Windows Forms)** 開發，提供輕量化、低資源佔用的深色質感桌面應用程式，達成以下四大目標：

* **現代深色護眼介面 (Dark Slate UI)**：採用深岩灰底色搭配高對比狀態標籤與扁平化大按鈕，夜間關燈操作不刺眼，狀態一目了然。
* **主機恆亮、螢幕獨立休眠**：透過 Win32 電源 API 鎖定主機保持清醒，但允許顯示器進入硬體斷電狀態。
* **防微震智慧閒置偵測 ($300\text{ px}$ 門檻)**：結合鍵盤輸入偵測與滑鼠累積位移演算法，過濾桌面震動雜訊；唯有按下鍵盤或明顯揮動滑鼠（累積超過 $300\text{ px}$）才重置閒置計時。
* **雙模式觸發與抗喚醒守護**：
  * **睡前自動模式**：點擊「開始守護」，閒置滿 5 分鐘自動關螢幕；若半夜被通知喚醒，每 5 分鐘自動補送關閉指令。
  * **即時手動模式**：點擊「立即關螢幕」，提供 3 秒緩衝時間讓使用者放開滑鼠，隨即強制熄滅螢幕並無縫銜接守護狀態。

---

## 3. 核心技術架構與演算法原理

### 3.1 Win32 API 技術對照表

| API 名稱 | 所屬 DLL | 核心用途 |
| :--- | :--- | :--- |
| `SetThreadExecutionState` | `kernel32.dll` | 傳入 `ES_CONTINUOUS \| ES_SYSTEM_REQUIRED`，強制系統核心保持運作不休眠，同時釋放螢幕關閉權限。 |
| `SendMessage` | `user32.dll` | 對 `HWND_BROADCAST (0xFFFF)` 發送 `WM_SYSCOMMAND` + `SC_MONITORPOWER (2)`，強制顯示器進入斷電關閉狀態。 |
| `GetLastInputInfo` | `user32.dll` | 取得系統最後一次收到硬體輸入的 `TickCount` 時間戳記，作為判斷輸入事件發生的基準。 |
| `GetCursorPos` | `user32.dll` | 讀取滑鼠游標當下的螢幕座標 $(X, Y)$，用於計算連續移動距離與區分鍵盤／滑鼠事件。 |

### 3.2 防微震操作判定演算法 (Anti-Jitter Logic)

程式透過每秒執行一次的巡檢計時器 (`MonitorTimer`) 進行狀態評估：

1. **硬體訊號比對**：若 `GetLastInputInfo` 回傳的 `dwTime` 發生變化，代表系統收到輸入訊號。
2. **鍵盤優先判定**：計算前後兩次游標座標的歐幾里得距離 $d = \sqrt{\Delta x^2 + \Delta y^2}$。若 $d = 0$，代表輸入來自**鍵盤按鍵**，立即判定為有效操作並歸零閒置時間。
3. **滑鼠累積位移過濾**：若 $d > 0$，將位移累加至 `accumulatedMouseDistance`。當累積距離 $\ge 300\text{ px}$ 時，判定為人為刻意晃動滑鼠並重置計時；若超過 $3\text{ 秒}$ 未繼續移動，則自動清空累積距離，徹底過濾環境微震。

---

## 4. UI 介面規劃與操作流程

### 4.1 介面配置規格

* **視窗尺寸與風格**：$440 \times 360\text{ px}$ 固定大小視窗，背景色碼 `RGB(24, 26, 32)`，字體採用 `Microsoft JhengHei UI`。
* **狀態儀表板**：
  * **狀態徽章**：即時顯示「待機中（灰色）」或「守護中（翠綠色）」。
  * **計時資訊面板**：動態更新「有效閒置時間（分：秒）」以及最近一次發送關螢幕指令的時間戳記。
* **三大功能按鈕**：
  1. `▶ 開始守護`（翠綠色）：啟動防休眠鎖定與 5 分鐘閒置偵測。
  2. `⏹ 停止守護`（警示紅）：解除所有電源鎖定，恢復 Windows 預設狀態。
  3. `⚡ 立即關螢幕（3 秒後執行並開啟守護）`（亮藍色）：執行 3 秒倒數緩衝後立刻關螢幕，並將虛擬閒置時間直接推進至 5 分鐘門檻，確保後續抗通知補關機制無縫啟動。

### 4.2 日常使用情境流程

```text
[白天正常使用] ──> 保持「待機中」，完全不干擾工作與娛樂
       │
       ▼ (準備就寢或離開座位)
[點擊「開始守護」或「立即關螢幕」]
       │
       ▼
[進入守護循環] ──> 主機保持運作 (下載/掛機不中斷)
       │
       ├──> 有效閒置 >= 5 分鐘 ──> 發送廣播指令強制關閉螢幕
       │
       ├──> 夜間 LINE 通知亮屏 ──> 無鍵盤/大幅滑鼠動作 ──> 5 分鐘後自動再次關螢幕
       │
       └──> 隔天按鍵盤或大範圍晃動滑鼠 ──> 喚醒螢幕 ──> 點擊「停止守護」恢復日常模式
```

---

## 5. 完整 C# 實作程式碼 (WinForms .NET 6 / .NET 8)

建立 **Windows Forms App (.NET)** 專案後，將 `Form1.cs` 替換為以下程式碼即可直接編譯執行：

```csharp
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScreenOffKeeperUI
{
    public class Form1 : Form
    {
        // ==========================================
        // 1. Win32 API 宣告
        // ==========================================
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern uint SetThreadExecutionState(uint esFlags);

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        private const uint WM_SYSCOMMAND = 0x0112;
        private const int SC_MONITORPOWER = 0xF170;
        private const int MONITOR_OFF = 2;

        private const uint ES_CONTINUOUS = 0x80000000;
        private const uint ES_SYSTEM_REQUIRED = 0x00000001;

        // ==========================================
        // 2. 狀態與邏輯參數
        // ==========================================
        private bool isGuarding = false;
        private readonly TimeSpan idleThreshold = TimeSpan.FromMinutes(5);   // 閒置門檻：5 分鐘
        private readonly TimeSpan retryCooldown = TimeSpan.FromMinutes(5);   // 抗通知重試間隔：5 分鐘
        private DateTime lastTurnOffTime = DateTime.MinValue;

        // 防微震與真實操作判定變數
        private POINT lastCheckedCursor;
        private uint lastRawInputTick = 0;
        private double accumulatedMouseDistance = 0;
        private DateTime virtualIdleStartTime = DateTime.Now;
        private const double IntentionalMoveThreshold = 300.0; // 滑鼠需累積移動超過 300 像素才算人為操作

        // ==========================================
        // 3. 現代深色 UI 元件
        // ==========================================
        private Label lblTitle;
        private Label lblStatusBadge;
        private Label lblTimerInfo;
        private Label lblSubHint;
        private Button btnStart;
        private Button btnStop;
        private Button btnSleepNow;
        private System.Windows.Forms.Timer monitorTimer;

        public Form1()
        {
            InitializeModernUI();
            InitializeLogic();
        }

        private void InitializeModernUI()
        {
            this.Text = "ScreenOff Keeper - 智慧螢幕守護";
            this.Size = new Size(440, 360);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(24, 26, 32);
            this.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Regular);

            lblTitle = new Label
            {
                Text = "螢幕電源守護控制台",
                ForeColor = Color.FromArgb(240, 244, 248),
                Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold),
                Location = new Point(28, 22),
                AutoSize = true
            };

            lblStatusBadge = new Label
            {
                Text = "● 目前狀態：待機中（未啟動守護）",
                ForeColor = Color.FromArgb(156, 163, 175),
                Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold),
                Location = new Point(30, 62),
                AutoSize = true
            };

            Panel infoPanel = new Panel
            {
                Location = new Point(30, 98),
                Size = new Size(364, 78),
                BackColor = Color.FromArgb(34, 38, 47)
            };

            lblTimerInfo = new Label
            {
                Text = "有效閒置時間：00 分 00 秒",
                ForeColor = Color.FromArgb(96, 165, 250),
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold),
                Location = new Point(16, 14),
                AutoSize = true
            };

            lblSubHint = new Label
            {
                Text = "提示：睡前請點擊「開始守護」或「立即關螢幕」",
                ForeColor = Color.FromArgb(156, 163, 175),
                Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular),
                Location = new Point(16, 44),
                AutoSize = true
            };

            infoPanel.Controls.Add(lblTimerInfo);
            infoPanel.Controls.Add(lblSubHint);

            btnStart = CreateFlatButton("▶ 開始守護", new Point(30, 196), new Size(174, 48), Color.FromArgb(16, 185, 129));
            btnStart.Click += BtnStart_Click;

            btnStop = CreateFlatButton("⏹ 停止守護", new Point(220, 196), new Size(174, 48), Color.FromArgb(75, 85, 99));
            btnStop.Enabled = false;
            btnStop.Click += BtnStop_Click;

            btnSleepNow = CreateFlatButton("⚡ 立即關螢幕（3 秒後執行並開啟守護）", new Point(30, 258), new Size(364, 46), Color.FromArgb(59, 130, 246));
            btnSleepNow.Click += BtnSleepNow_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblStatusBadge);
            this.Controls.Add(infoPanel);
            this.Controls.Add(btnStart);
            this.Controls.Add(btnStop);
            this.Controls.Add(btnSleepNow);
        }

        private Button CreateFlatButton(string text, Point location, Size size, Color bgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = location,
                Size = size,
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void InitializeLogic()
        {
            GetCursorPos(out lastCheckedCursor);
            lastRawInputTick = GetSystemLastInputTick();
            virtualIdleStartTime = DateTime.Now;

            monitorTimer = new System.Windows.Forms.Timer();
            monitorTimer.Interval = 1000;
            monitorTimer.Tick += MonitorTimer_Tick;
            monitorTimer.Start();
        }

        // ==========================================
        // 4. 按鈕事件處理
        // ==========================================
        private void BtnStart_Click(object sender, EventArgs e) => StartGuardingMode();

        private void BtnStop_Click(object sender, EventArgs e) => StopGuardingMode();

        private async void BtnSleepNow_Click(object sender, EventArgs e)
        {
            if (!isGuarding)
            {
                StartGuardingMode();
            }

            btnSleepNow.Enabled = false;
            for (int i = 3; i > 0; i--)
            {
                btnSleepNow.Text = $"⏳ 請放開滑鼠，{i} 秒後關閉螢幕...";
                await Task.Delay(1000);
            }

            TurnOffScreen();
            lastTurnOffTime = DateTime.Now;
            virtualIdleStartTime = DateTime.Now.Subtract(idleThreshold);
            accumulatedMouseDistance = 0;

            btnSleepNow.Text = "⚡ 立即關螢幕（3 秒後執行並開啟守護）";
            btnSleepNow.Enabled = true;
        }

        private void StartGuardingMode()
        {
            isGuarding = true;
            virtualIdleStartTime = DateTime.Now;
            accumulatedMouseDistance = 0;
            lastTurnOffTime = DateTime.MinValue;

            SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED);

            lblStatusBadge.Text = "● 目前狀態：守護中（主機不休眠 / 閒置 5 分鐘關螢幕）";
            lblStatusBadge.ForeColor = Color.FromArgb(52, 211, 153);
            lblSubHint.Text = "防微震已啟動：需按鍵盤或明顯移動滑鼠才會重置倒數";

            btnStart.Enabled = false;
            btnStart.BackColor = Color.FromArgb(31, 41, 55);
            btnStop.Enabled = true;
            btnStop.BackColor = Color.FromArgb(239, 68, 68);
        }

        private void StopGuardingMode()
        {
            isGuarding = false;
            SetThreadExecutionState(ES_CONTINUOUS);

            lblStatusBadge.Text = "● 目前狀態：待機中（已解除所有電源鎖定）";
            lblStatusBadge.ForeColor = Color.FromArgb(156, 163, 175);
            lblTimerInfo.Text = "有效閒置時間：已暫停偵測";
            lblSubHint.Text = "提示：白天使用電腦時保持待機即可，睡前再按開始";

            btnStart.Enabled = true;
            btnStart.BackColor = Color.FromArgb(16, 185, 129);
            btnStop.Enabled = false;
            btnStop.BackColor = Color.FromArgb(75, 85, 99);
        }

        // ==========================================
        // 5. 核心巡檢與防微震偵測邏輯
        // ==========================================
        private void MonitorTimer_Tick(object sender, EventArgs e)
        {
            if (!isGuarding) return;

            uint currentRawTick = GetSystemLastInputTick();
            GetCursorPos(out POINT currentCursor);

            if (currentRawTick != lastRawInputTick)
            {
                double dx = currentCursor.X - lastCheckedCursor.X;
                double dy = currentCursor.Y - lastCheckedCursor.Y;
                double distance = Math.Sqrt(dx * dx + dy * dy);

                if (distance == 0)
                {
                    ResetUserActivity();
                }
                else
                {
                    accumulatedMouseDistance += distance;
                    if (accumulatedMouseDistance >= IntentionalMoveThreshold)
                    {
                        ResetUserActivity();
                    }
                }

                lastRawInputTick = currentRawTick;
                lastCheckedCursor = currentCursor;
            }
            else
            {
                if ((uint)Environment.TickCount - currentRawTick > 3000)
                {
                    accumulatedMouseDistance = 0;
                }
            }

            TimeSpan effectiveIdle = DateTime.Now - virtualIdleStartTime;
            lblTimerInfo.Text = $"有效閒置時間：{(int)effectiveIdle.TotalMinutes:D2} 分 {effectiveIdle.Seconds:D2} 秒";

            if (effectiveIdle >= idleThreshold && (DateTime.Now - lastTurnOffTime) >= retryCooldown)
            {
                TurnOffScreen();
                lastTurnOffTime = DateTime.Now;
                lblSubHint.Text = $"[{DateTime.Now:HH:mm:ss}] 已發送關閉螢幕指令（持續守護抗喚醒中）";
            }
        }

        private void ResetUserActivity()
        {
            virtualIdleStartTime = DateTime.Now;
            accumulatedMouseDistance = 0;
            lastTurnOffTime = DateTime.MinValue;
        }

        private uint GetSystemLastInputTick()
        {
            LASTINPUTINFO lii = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO)) };
            return GetLastInputInfo(ref lii) ? lii.dwTime : 0;
        }

        private void TurnOffScreen()
        {
            IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);
            SendMessage(HWND_BROADCAST, WM_SYSCOMMAND, (IntPtr)SC_MONITORPOWER, (IntPtr)MONITOR_OFF);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SetThreadExecutionState(ES_CONTINUOUS);
            base.OnFormClosing(e);
        }
    }
}
```

---

## 6. 後續擴充方向 (Roadmap)

* **V1.1 系統匣常駐 (System Tray)**：支援縮小至右下角系統匣圖示並提供右鍵快捷選單（開始守護 / 立即關螢幕 / 結束程式）。
* **V1.2 參數自訂化**：於介面上新增下拉選單或數值調整框，允許使用者自由設定閒置時間（$1 \sim 30\text{ 分鐘}$）與滑鼠防微震靈敏度。
* **V1.3 排程自動化**：支援設定每日固定時間（例如凌晨 `01:00`）自動啟動守護模式，無需手動點擊。