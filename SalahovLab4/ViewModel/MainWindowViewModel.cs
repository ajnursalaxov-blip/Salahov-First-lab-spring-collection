using System.Windows;
using SalahovLab4.Helper;
using SalahovLab4.View;

namespace SalahovLab4.ViewModel
{
    public class MainWindowViewModel
    {
        public RelayCommand EmployeeCommand { get; }
        public RelayCommand RoleCommand { get; }
        public RelayCommand ToggleThemeCommand { get; }

        public MainWindowViewModel()
        {
            EmployeeCommand = new RelayCommand(_ => new WindowEmployee().Show());
            RoleCommand = new RelayCommand(_ => new WindowRole().Show());
            ToggleThemeCommand = new RelayCommand(_ => ThemeManager.Instance.IsDarkTheme = !ThemeManager.Instance.IsDarkTheme);
        }
    }
}