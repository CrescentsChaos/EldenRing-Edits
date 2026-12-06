namespace ERNPCedits;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // crisp text on high-DPI screens: all sizes in the UI go through Theme.S()
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Theme.InitDpi();
        Application.ThreadException += delegate (object s, System.Threading.ThreadExceptionEventArgs e)
        {
            MessageBox.Show("Unexpected error: " + e.Exception.Message, "ERedits", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        Application.Run(new MainForm());
    }
}
