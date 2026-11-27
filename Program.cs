using MonopolioPortugalFinal.UI;

namespace MonopolioPortugalFinal;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
 