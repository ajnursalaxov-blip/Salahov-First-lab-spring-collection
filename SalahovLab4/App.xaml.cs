using System.Windows;
using SalahovLab4.Helper;

namespace SalahovLab4
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ThemeManager.Instance.ApplyTheme();
        }
    }
}