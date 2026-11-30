using System.Globalization;

namespace ScreenOffKeeper;

public enum AppLanguage
{
    ZhTW,
    En,
    Ja
}

/// <summary>單一語言的所有介面文字。含 {0} 的字串需搭配 string.Format 使用。</summary>
public sealed class UiStrings
{
    public required string LanguageName { get; init; }
    public required string FontFamily { get; init; }

    public required string AppName { get; init; }
    public required string WindowTitle { get; init; }
    public required string AlreadyRunning { get; init; }

    public required string StatusInitial { get; init; }
    public required string StatusStopped { get; init; }
    public required string StatusGuarding { get; init; }

    /// <summary>{0}=分, {1}=秒</summary>
    public required string IdleTime { get; init; }
    public required string IdlePaused { get; init; }

    public required string HintInitial { get; init; }
    public required string HintGuarding { get; init; }
    public required string HintStopped { get; init; }
    /// <summary>{0}=時間</summary>
    public required string HintAutoOff { get; init; }
    /// <summary>{0}=時間</summary>
    public required string HintManualOff { get; init; }

    public required string BtnStart { get; init; }
    public required string BtnStop { get; init; }
    public required string BtnSleepNow { get; init; }
    /// <summary>{0}=剩餘秒數</summary>
    public required string BtnCountdown { get; init; }
}

public static class Localization
{
    private static readonly Dictionary<AppLanguage, UiStrings> Table = new()
    {
        [AppLanguage.ZhTW] = new UiStrings
        {
            LanguageName = "繁體中文",
            FontFamily = "Microsoft JhengHei UI",
            AppName = "螢幕熄燈守門員",
            WindowTitle = "螢幕熄燈守門員 - Screen Off Keeper",
            AlreadyRunning = "螢幕熄燈守門員已經在執行中了。",
            StatusInitial = "● 目前狀態：待機中（尚未開始守護）",
            StatusStopped = "● 目前狀態：待機中（已解除所有電源鎖定）",
            StatusGuarding = "● 守護中（主機不休眠・閒置 5 分鐘關螢幕）",
            IdleTime = "有效閒置時間：{0:D2} 分 {1:D2} 秒",
            IdlePaused = "有效閒置時間：已暫停偵測",
            HintInitial = "提示：睡前請按「開始守護」或「立即關螢幕」",
            HintGuarding = "防微震已啟動：按鍵盤或明顯移動滑鼠才會重新計時",
            HintStopped = "提示：白天用電腦時維持待機就好，睡前再按開始",
            HintAutoOff = "[{0}] 已送出關螢幕指令（持續守護，防止螢幕被叫醒）",
            HintManualOff = "[{0}] 已立即關閉螢幕（持續守護，防止螢幕被叫醒）",
            BtnStart = "▶ 開始守護",
            BtnStop = "⏹ 停止守護",
            BtnSleepNow = "⚡ 立即關螢幕（3 秒後執行並開始守護）",
            BtnCountdown = "⏳ 請放開滑鼠，{0} 秒後關閉螢幕…"
        },
        [AppLanguage.En] = new UiStrings
        {
            LanguageName = "English",
            FontFamily = "Segoe UI",
            AppName = "Screen Off Keeper",
            WindowTitle = "Screen Off Keeper",
            AlreadyRunning = "Screen Off Keeper is already running.",
            StatusInitial = "● Status: Idle (not guarding)",
            StatusStopped = "● Status: Idle (power settings restored)",
            StatusGuarding = "● Guarding: PC stays awake, screen off at 5 min",
            IdleTime = "Idle time: {0:D2} min {1:D2} sec",
            IdlePaused = "Idle time: detection paused",
            HintInitial = "Tip: before bed, click \"Start Guard\" or \"Screen Off Now\"",
            HintGuarding = "Jitter filter on: only a key press or a clear mouse movement resets the timer",
            HintStopped = "Tip: leave it idle during the day and start guarding at bedtime",
            HintAutoOff = "[{0}] Screen turned off (still guarding against wake-ups)",
            HintManualOff = "[{0}] Screen turned off now (still guarding against wake-ups)",
            BtnStart = "▶ Start Guard",
            BtnStop = "⏹ Stop Guard",
            BtnSleepNow = "⚡ Screen Off Now (in 3 sec, starts guarding)",
            BtnCountdown = "⏳ Let go of the mouse, screen off in {0} sec…"
        },
        [AppLanguage.Ja] = new UiStrings
        {
            LanguageName = "日本語",
            FontFamily = "Yu Gothic UI",
            AppName = "画面消灯キーパー",
            WindowTitle = "画面消灯キーパー - Screen Off Keeper",
            AlreadyRunning = "画面消灯キーパーはすでに起動しています。",
            StatusInitial = "● 状態：待機中（ガードは未開始）",
            StatusStopped = "● 状態：待機中（電源設定を元に戻しました）",
            StatusGuarding = "● ガード中（スリープ防止・5分で画面オフ）",
            IdleTime = "無操作時間：{0:D2}分{1:D2}秒",
            IdlePaused = "無操作時間：検出を停止中",
            HintInitial = "ヒント：寝る前に「ガード開始」か「今すぐ画面オフ」を押してください",
            HintGuarding = "ブレ対策オン：キー入力か、はっきりしたマウス操作でカウントがリセットされます",
            HintStopped = "ヒント：日中は待機のままでOK。寝る前にガードを開始しましょう",
            HintAutoOff = "[{0}] 画面をオフにしました（再点灯に備えてガード中）",
            HintManualOff = "[{0}] すぐに画面をオフにしました（再点灯に備えてガード中）",
            BtnStart = "▶ ガード開始",
            BtnStop = "⏹ ガード停止",
            BtnSleepNow = "⚡ 今すぐ画面オフ（3秒後に実行・ガード開始）",
            BtnCountdown = "⏳ マウスから手を離してください（あと{0}秒で画面オフ）"
        }
    };

    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "screen_off_keeper", "settings.ini");

    public static AppLanguage Current { get; private set; } = AppLanguage.En;

    public static UiStrings S => Table[Current];

    public static UiStrings For(AppLanguage lang) => Table[lang];

    public static IEnumerable<AppLanguage> All => Table.Keys;

    public static event EventHandler? LanguageChanged;

    /// <summary>
    /// 決定啟動語言：命令列 --lang=xx（不儲存）＞ 已儲存的設定 ＞ Windows 顯示語言。
    /// </summary>
    public static void Initialize(string[] args)
    {
        foreach (var arg in args)
        {
            if (arg.StartsWith("--lang=", StringComparison.OrdinalIgnoreCase) &&
                TryParse(arg["--lang=".Length..], out var fromArg))
            {
                Current = fromArg;
                return;
            }
        }

        Current = LoadSaved() ?? FromCulture(CultureInfo.CurrentUICulture);
    }

    public static void SetLanguage(AppLanguage lang)
    {
        if (lang == Current) return;
        Current = lang;
        Save(lang);
        LanguageChanged?.Invoke(null, EventArgs.Empty);
    }

    private static AppLanguage FromCulture(CultureInfo culture) =>
        culture.TwoLetterISOLanguageName switch
        {
            "zh" => AppLanguage.ZhTW,
            "ja" => AppLanguage.Ja,
            _ => AppLanguage.En
        };

    private static bool TryParse(string code, out AppLanguage lang)
    {
        switch (code.Trim().ToLowerInvariant())
        {
            case "zh": case "zh-tw": case "zh-hant": lang = AppLanguage.ZhTW; return true;
            case "en": case "en-us": lang = AppLanguage.En; return true;
            case "ja": case "ja-jp": lang = AppLanguage.Ja; return true;
            default: lang = default; return false;
        }
    }

    private static string ToCode(AppLanguage lang) => lang switch
    {
        AppLanguage.ZhTW => "zh-TW",
        AppLanguage.Ja => "ja",
        _ => "en"
    };

    private static AppLanguage? LoadSaved()
    {
        try
        {
            if (!File.Exists(SettingsPath)) return null;
            foreach (var line in File.ReadAllLines(SettingsPath))
            {
                var parts = line.Split('=', 2);
                if (parts.Length == 2 && parts[0].Trim() == "language" && TryParse(parts[1], out var lang))
                    return lang;
            }
        }
        catch (Exception)
        {
            // 設定檔讀不到就改用系統語言
        }
        return null;
    }

    private static void Save(AppLanguage lang)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, $"language={ToCode(lang)}{Environment.NewLine}");
        }
        catch (Exception)
        {
            // 無法寫入時僅本次生效
        }
    }
}
