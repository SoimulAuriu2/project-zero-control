using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Threading;

namespace ZeroBuilder.Control
{
    public partial class App : Application
    {
        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int dwProcessId);

        protected override void OnStartup(StartupEventArgs e)
        {
            CleanupSelfUpdateOldBinary();

            foreach (var arg in e.Args)
            {
                if (arg.Equals("--version", StringComparison.OrdinalIgnoreCase))
                {
                    try { AttachConsole(-1); } catch { }
                    Console.WriteLine(ControlEngine.CurrentAppVersion);
                    Shutdown(0);
                    return;
                }

                if (arg.Equals("--sync-icons", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        ControlEngine.RunHeadlessIconSyncIfNeeded();
                    }
                    catch { }
                    Shutdown(0);
                    return;
                }
            }

            DispatcherUnhandledException += OnDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += (_, args) => ReportCrash(args.ExceptionObject);

            base.OnStartup(e);
            var win = new MainWindow();
            MainWindow = win;
            win.Show();
        }

        private bool _reportingCrash;

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            e.Handled = true;
            ReportCrash(e.Exception);
            // Without a loaded window there is nothing left to return to.
            if (MainWindow?.IsLoaded != true) Shutdown(1);
        }

        private void ReportCrash(object error)
        {
            string logNote = string.Empty;
            try
            {
                string log = Path.Combine(ControlEngine.LogsDir, "ProjectZeroControl-Error.log");
                Directory.CreateDirectory(ControlEngine.LogsDir);
                File.AppendAllText(log, $"[{DateTime.Now:u}] v{ControlEngine.CurrentAppVersion} {error}{Environment.NewLine}{Environment.NewLine}");
                logNote = $"\n\nDetails were saved to:\n{log}";
            }
            catch { }

            // The message box pumps messages, so a repeating error must not stack dialogs.
            if (_reportingCrash) return;
            _reportingCrash = true;
            try
            {
                string message = (error as Exception)?.GetBaseException().Message ?? "Unknown error.";
                MessageBox.Show(
                    $"Project Zero Control ran into a problem:\n\n{message}{logNote}",
                    "Project Zero Control",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally { _reportingCrash = false; }
        }

        private static void CleanupSelfUpdateOldBinary()
        {
            try
            {
                string selfPath = Assembly.GetExecutingAssembly().Location;
                string oldPath = selfPath + ".old";
                if (File.Exists(oldPath)) File.Delete(oldPath);
            }
            catch { }
        }
    }
}
