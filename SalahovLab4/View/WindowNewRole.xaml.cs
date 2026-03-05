using System.Windows;
using System.Windows.Controls;
using SalahovLab4.Helper;

namespace SalahovLab4.View
{
    public partial class WindowNewRole : Window
    {
        public WindowNewRole()
        {
            InitializeComponent();
            Loaded += WindowNewRole_Loaded;
            ThemeManager.ThemeChanged += OnThemeChanged;
            Closed += WindowNewRole_Closed;
        }

        private void WindowNewRole_Loaded(object sender, RoutedEventArgs e) => ApplyTheme();
        private void WindowNewRole_Closed(object sender, System.EventArgs e) => ThemeManager.ThemeChanged -= OnThemeChanged;
        private void OnThemeChanged(object sender, System.EventArgs e) => ApplyTheme();

        private void ApplyTheme()
        {
            if (Application.Current.Resources.Contains("WindowStyle"))
                Style = Application.Current.Resources["WindowStyle"] as Style;
            ApplyStylesToChildren(this);
        }

        private void ApplyStylesToChildren(DependencyObject parent)
        {
            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
                if (child is FrameworkElement element)
                    ApplyStyleToElement(element);
                ApplyStylesToChildren(child);
            }
        }

        private void ApplyStyleToElement(FrameworkElement element)
        {
            var type = element.GetType();
            var styleKey = GetStyleKeyForType(type);
            if (styleKey != null && Application.Current.Resources.Contains(styleKey))
                element.Style = Application.Current.Resources[styleKey] as Style;
        }

        private string GetStyleKeyForType(System.Type type)
        {
            if (type == typeof(Button)) return "ButtonStyle";
            if (type == typeof(TextBox)) return "TextBoxStyle";
            if (type == typeof(Label)) return "LabelStyle";
            if (type == typeof(StackPanel)) return "StackPanelStyle";
            return null;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e) => DialogResult = true;
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}