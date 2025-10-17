using System.Globalization;
using System.Windows;

namespace WPF_EasyRest
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Standardkultur global auf Deutsch (Deutschland)
            var culture = CultureInfo.GetCultureInfo("de-DE");

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            base.OnStartup(e);
        }
        protected override void OnExit(ExitEventArgs e)
        {
            WPF_EasyRest.Models.BestellManager.Speichern();
            base.OnExit(e);
        }

    }
}
