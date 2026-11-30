namespace ScreenOffKeeper;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        Localization.Initialize(args);

        // 單一執行個體：避免重複開啟造成多組電源鎖定與重複關螢幕
        using var mutex = new Mutex(true, @"Local\ScreenOffKeeper_SingleInstance", out bool createdNew);
        if (!createdNew)
        {
            MessageBox.Show(Localization.S.AlreadyRunning, Localization.S.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
