using ExportControlApp_v1._0;
using System;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => MessageBox.Show(
                e.Exception is ApiException ? e.Exception.Message : "Не удалось выполнить действие. " + e.Exception.Message,
                "Система экспортного контроля", MessageBoxButtons.OK, MessageBoxIcon.Information);

            while (true)
            {
                using (var loginForm = new LoginForm())
                    if (loginForm.ShowDialog() != DialogResult.OK) return;
                using (var form = new MainForm())
                {
                    Application.Run(form);
                    if (AppConnection.UseApi)
                    {
                        try { ApiClient.LogoutAsync().GetAwaiter().GetResult(); }
                        catch (ApiException) { }
                    }
                    return;
                }
            }
        }
    }
}
