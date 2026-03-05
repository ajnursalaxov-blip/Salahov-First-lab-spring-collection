using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SalahovLab4.Helper;
using SalahovLab4.ViewModel;

namespace SalahovLab4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();

            ThemeManager.ThemeChanged += OnThemeChanged;
            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e) => ApplyWindowStyle();
        private void MainWindow_Closed(object sender, System.EventArgs e) => ThemeManager.ThemeChanged -= OnThemeChanged;
        private void OnThemeChanged(object sender, System.EventArgs e) => ApplyWindowStyle();

        private void ApplyWindowStyle()
        {
            if (Application.Current.Resources.Contains("WindowStyle"))
                Style = Application.Current.Resources["WindowStyle"] as Style;
            ApplyStylesToChildren(this);
        }

        private void ApplyStylesToChildren(DependencyObject parent)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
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
            if (type == typeof(Menu)) return "MenuStyle";
            if (type == typeof(MenuItem)) return "MenuItemStyle";
            if (type == typeof(ListView)) return "ListViewStyle";
            if (type == typeof(TextBox)) return "TextBoxStyle";
            if (type == typeof(ComboBox)) return "ComboBoxStyle";
            if (type == typeof(Label)) return "LabelStyle";
            if (type == typeof(DatePicker)) return "DatePickerStyle";
            if (type == typeof(StackPanel)) return "StackPanelStyle";
            return null;
        }
    }
}