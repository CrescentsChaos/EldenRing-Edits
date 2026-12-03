namespace ERNPCedits;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.ThreadException += delegate (object s, System.Threading.ThreadExceptionEventArgs e)
        {
            MessageBox.Show("Unexpected error: " + e.Exception.Message, "Summoner", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        Application.Run(new MainForm());
    }
}
