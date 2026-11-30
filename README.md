<p align="center">
  <img src="assets/logo-full.svg" alt="螢幕熄燈守門員｜Screen Off Keeper" width="600">
</p>

<p align="center">
  <strong>繁體中文</strong> ｜ <a href="README.en.md">English</a> ｜ <a href="https://screenoff.stack-base.com/">官方網站</a>
</p>

<p align="center">
  <a href="https://screenoff.stack-base.com/"><img src="https://img.shields.io/badge/%E5%AE%98%E6%96%B9%E7%B6%B2%E7%AB%99-screenoff.stack--base.com-3B82F6" alt="官方網站"></a>
  <a href="https://github.com/bruce-yang-422/screen-off-keeper/releases/latest"><img src="https://img.shields.io/github/v/release/bruce-yang-422/screen-off-keeper?label=%E6%9C%80%E6%96%B0%E7%89%88%E6%9C%AC&color=10B981" alt="最新版本"></a>
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%2F%2011-0078D6" alt="Windows 10 / 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10">
  <img src="https://img.shields.io/badge/UI-WinForms-10B981" alt="WinForms">
</p>

**螢幕熄燈守門員**是一款 Windows 小工具，讓**電腦主機保持全速運作、不進入睡眠**，同時讓**螢幕確實熄燈**。適合在下載檔案、編譯程式、執行 AI 運算或掛機時使用：省電、延長面板壽命，晚上也不會被螢幕光吵醒。

## 程式畫面

| 待機中 | 守護中 |
| :---: | :---: |
| ![待機中畫面](docs/images/screenshot-idle-zh-TW.png) | ![守護中畫面](docs/images/screenshot-guarding-zh-TW.png) |

介面支援**繁體中文、英文、日文**，各語言的用字都依當地日常習慣撰寫：

| English | 日本語 |
| :---: | :---: |
| ![英文介面](docs/images/screenshot-guarding-en.png) | ![日文介面](docs/images/screenshot-guarding-ja.png) |

## 為什麼需要這個工具

只靠 Windows 內建的電源設定，常常會遇到以下問題：

1. **背景程式擋住螢幕關閉**：影音網頁、通訊軟體或下載工具會要求系統保持螢幕開啟，螢幕就一直不熄。
2. **通知把螢幕叫醒**：LINE 訊息、Windows 更新等通知會把已經關掉的螢幕重新點亮，而且之後一直亮著。
3. **滑鼠微震被當成有人在用**：高靈敏度的電競滑鼠只要因桌面震動移動 1～2 像素，系統就會重新計算閒置時間。
4. **缺少一鍵切換**：白天和睡前的需求不同，需要一鍵開關守護模式，也需要「現在就關螢幕」的按鈕。

## 功能特色

- **主機不休眠、螢幕照常熄燈**：鎖定系統保持運作，但不阻擋顯示器關閉。
- **防微震閒置偵測**：按下鍵盤或滑鼠按鍵會立即重置閒置計時；滑鼠則要**累積移動超過 300 像素**才算有人在操作。滑鼠停止移動 3 秒後，累積距離會自動歸零，桌面的細微震動不會被誤判。
- **閒置 5 分鐘自動關螢幕**：開始守護後，有效閒置滿 5 分鐘就關閉螢幕。
- **抗喚醒**：螢幕被通知叫醒後，只要沒有人實際操作，每 5 分鐘會再補送一次關螢幕指令。
- **立即關螢幕**：倒數 3 秒讓你放開滑鼠後立刻關螢幕，並自動進入守護狀態。
- **深色介面**：深岩灰底色搭配高對比狀態顯示，夜間關燈操作不刺眼。
- **多國語言**：支援繁體中文、English、日本語。第一次開啟時會依 Windows 顯示語言自動選擇，也可以從右上角的語言選單隨時切換。
- **免安裝、單一執行檔**：已內含 .NET 執行環境，下載後雙擊就能使用，不需要系統管理員權限。
- **避免重複開啟**：同一時間只會有一個程式在執行。

## 下載

到 [Releases 頁面](https://github.com/bruce-yang-422/screen-off-keeper/releases/latest)下載最新版的 `screen_off_keeper_v版本號.exe`，雙擊就能執行。想先看完整介紹，可以到官方網站 [screenoff.stack-base.com](https://screenoff.stack-base.com/)。

- 免安裝、單一執行檔，已內含 .NET 執行環境
- 不需要系統管理員權限
- 每個版本的 Release 說明都附有 SHA-256 校驗碼，可以確認下載的檔案是否完整

> [!WARNING]
> 執行檔沒有數位簽章，第一次執行時 Windows SmartScreen 可能會跳出「Windows 已保護您的電腦」。請點「其他資訊」→「仍要執行」。

## 使用方式

| 按鈕 | 功能 |
| :--- | :--- |
| ▶ 開始守護 | 主機保持運作，並開始偵測閒置；閒置滿 5 分鐘後關閉螢幕 |
| ⏹ 停止守護 | 解除所有電源鎖定，恢復 Windows 預設的電源行為 |
| ⚡ 立即關螢幕 | 倒數 3 秒後關閉螢幕，並自動開啟守護（倒數中按「停止守護」可取消） |

日常使用流程：

```text
[白天正常使用] ──> 保持「待機中」，不影響工作與娛樂
       │
       ▼ (準備睡覺或離開座位)
[點擊「開始守護」或「立即關螢幕」]
       │
       ▼
[進入守護] ──> 主機保持運作（下載、掛機不中斷）
       │
       ├──> 有效閒置滿 5 分鐘 ──> 關閉螢幕
       │
       ├──> 半夜被通知叫醒螢幕 ──> 沒有人操作 ──> 5 分鐘後再次關閉螢幕
       │
       └──> 隔天按鍵盤或大幅移動滑鼠 ──> 螢幕亮起 ──> 點擊「停止守護」回到日常模式
```

> [!NOTE]
> 關閉程式時會自動解除電源鎖定，系統會恢復原本的睡眠設定。

## 切換語言

| 語言 | 程式名稱 | 字型 |
| :--- | :--- | :--- |
| 繁體中文 | 螢幕熄燈守門員 | Microsoft JhengHei UI |
| English | Screen Off Keeper | Segoe UI |
| 日本語 | 画面消灯キーパー | Yu Gothic UI |

- **自動選擇**：第一次開啟時，Windows 顯示語言是中文就用繁體中文，日文就用日文，其他語言一律用英文。
- **手動切換**：點擊視窗右上角的語言選單，選擇後立即生效。你選的語言會存在 `%APPDATA%\screen_off_keeper\settings.ini`，下次開啟沿用。
- **命令列指定**：用 `--lang=zh-TW`、`--lang=en` 或 `--lang=ja` 啟動，只影響這次執行，不會改變已儲存的設定。

```powershell
screen_off_keeper.exe --lang=ja
```

## 系統需求

- Windows 10 或 Windows 11（64 位元）
- 使用免安裝版不需要另外安裝 .NET；自行編譯則需要 [.NET 10 SDK](https://dotnet.microsoft.com/download)

## 從原始碼編譯

一般編譯：

```powershell
dotnet build -c Release
```

打包成免安裝的單一執行檔（內含 .NET 執行環境）：

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o publish
```

產生的檔案是 `publish/screen_off_keeper.exe`，可以直接複製到其他電腦使用。

## 運作原理

### 使用的 Windows API

| API | 來源 | 用途 |
| :--- | :--- | :--- |
| `SetThreadExecutionState` | `kernel32.dll` | 傳入 `ES_CONTINUOUS \| ES_SYSTEM_REQUIRED`，讓系統保持運作不休眠，但不要求螢幕保持開啟 |
| `SendMessage` | `user32.dll` | 送出 `WM_SYSCOMMAND` + `SC_MONITORPOWER (2)`，關閉顯示器 |
| `GetLastInputInfo` | `user32.dll` | 取得系統最後一次收到鍵盤或滑鼠輸入的時間 |
| `GetCursorPos` | `user32.dll` | 讀取滑鼠游標座標，用來計算移動距離 |

關螢幕指令是送給程式自己的視窗，由 Windows 預設的視窗處理程序執行。這樣不會因為其他程式沒有回應而讓本程式卡住。

### 防微震判定

程式每秒檢查一次：

1. 如果「最後一次輸入時間」有變，代表系統收到了輸入。
2. 計算游標前後兩次座標的距離 $d = \sqrt{\Delta x^2 + \Delta y^2}$。
   - $d = 0$：輸入來自鍵盤或滑鼠點擊，視為有人在操作，閒置時間歸零。
   - $d > 0$：把距離加進累積值；累積滿 300 像素才視為有人在操作。
3. 超過 3 秒沒有新的輸入，累積距離歸零。

## 專案結構

```text
screen_off_keeper/
├── assets/
│   ├── app.ico              # 程式圖示（16～256 px 多尺寸）
│   ├── logo-icon.svg        # 方形圖示
│   ├── logo-full.svg        # 橫式 Logo（圖示＋文字）
│   ├── og-image.svg / .jpg  # 社群分享預覽圖（SVG 原檔與 1200×630 JPG）
│   └── apple-touch-icon.png # 網站的 iOS 主畫面圖示
├── docs/images/             # 程式截圖（三種語言）
├── index.html               # 官方網站（GitHub Pages）
├── CNAME                    # 網站自訂網域 screenoff.stack-base.com
├── robots.txt / sitemap.xml # 搜尋引擎設定
├── Localization.cs          # 多國語言文字、語言偵測與設定儲存
├── MainForm.cs              # 主視窗、按鈕與巡檢邏輯
├── NativeMethods.cs         # Windows API 宣告
├── Program.cs               # 程式進入點、避免重複開啟
├── ScreenOffKeeper.csproj   # 專案設定
└── code_artifact.md         # 原始開發企劃書
```

## 未來規劃

- **V1.1 系統匣常駐**：縮小到右下角系統匣，右鍵選單提供「開始守護」、「立即關螢幕」、「結束程式」。
- **V1.2 自訂參數**：可自行設定閒置時間（1～30 分鐘）和滑鼠防微震靈敏度。
- **V1.3 排程自動化**：每天固定時間（例如凌晨 01:00）自動開始守護。
