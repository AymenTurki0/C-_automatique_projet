using System.Windows;

namespace RL_automatique
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Global exception handling
            this.DispatcherUnhandledException += (sender, ex) =>
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Exception.Message}", 
                               "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                ex.Handled = true;
            };
            
            // Application startup message
            System.Console.WriteLine("RL_automatique - Transfer Function Analyzer Starting...");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            System.Console.WriteLine("RL_automatique - Application Closing...");
            base.OnExit(e);
        }
    }
}