using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml;
using Newtonsoft.Json;

namespace SalahovLab4.Helper
{
    public class ThemeManager : INotifyPropertyChanged
    {
        private static ThemeManager _instance;
        private bool _isDarkTheme = true;
        private const string SettingsFile = "theme_settings.json";

        public static ThemeManager Instance => _instance ?? (_instance = new ThemeManager());

        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (_isDarkTheme != value)
                {
                    _isDarkTheme = value;
                    OnPropertyChanged();
                    ApplyTheme();
                    SaveTheme();
                    ThemeChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public static event EventHandler ThemeChanged;

        private ThemeManager() => LoadTheme();

        public void ApplyTheme()
        {
            if (Application.Current == null) return;
            try
            {
                var resources = Application.Current.Resources;
                resources.Clear();
                if (IsDarkTheme) ApplyDarkTheme(resources);
                else ApplyLightTheme(resources);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения темы: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyDarkTheme(ResourceDictionary resources)
        {
            var bg = ColorFromHex("#FF2D2D30");
            var fg = ColorFromHex("#FFF1F1F1");
            var brd = ColorFromHex("#FF555555");
            var ctrl = ColorFromHex("#FF3E3E42");
            var hov = ColorFromHex("#FF007ACC");
            var press = ColorFromHex("#FF005799");
            var listBg = ColorFromHex("#FF252526");

            AddBrushes(resources, bg, fg, brd, ctrl, hov, press, listBg);
            AddStyles(resources);
        }

        private void ApplyLightTheme(ResourceDictionary resources)
        {
            var bg = ColorFromHex("#FFFFFFFF");
            var fg = ColorFromHex("#FF000000");
            var brd = ColorFromHex("#FFCCCCCC");
            var ctrl = ColorFromHex("#FFF0F0F0");
            var hov = ColorFromHex("#FFE6F3FF");
            var press = ColorFromHex("#FFCCE4FF");
            var listBg = ColorFromHex("#FFFFFFFF");

            AddBrushes(resources, bg, fg, brd, ctrl, hov, press, listBg);
            AddStyles(resources);
        }

        private Color ColorFromHex(string hex) => (Color)ColorConverter.ConvertFromString(hex);

        private void AddBrushes(ResourceDictionary res, Color bg, Color fg, Color brd, Color ctrl, Color hov, Color press, Color listBg)
        {
            res["BackgroundBrush"] = new SolidColorBrush(bg);
            res["ForegroundBrush"] = new SolidColorBrush(fg);
            res["BorderBrush"] = new SolidColorBrush(brd);
            res["ControlBrush"] = new SolidColorBrush(ctrl);
            res["HoverBrush"] = new SolidColorBrush(hov);
            res["PressedBrush"] = new SolidColorBrush(press);
            res["ListBackgroundBrush"] = new SolidColorBrush(listBg);
        }

        private void AddStyles(ResourceDictionary res)
        {
            var bg = (SolidColorBrush)res["BackgroundBrush"];
            var fg = (SolidColorBrush)res["ForegroundBrush"];
            var brd = (SolidColorBrush)res["BorderBrush"];
            var ctrl = (SolidColorBrush)res["ControlBrush"];
            var hov = (SolidColorBrush)res["HoverBrush"];
            var press = (SolidColorBrush)res["PressedBrush"];
            var listBg = (SolidColorBrush)res["ListBackgroundBrush"];

            res["WindowStyle"] = CreateWindowStyle(bg, fg);
            res["ButtonStyle"] = CreateButtonStyle(ctrl, fg, brd, hov, press);
            res["ListViewStyle"] = CreateListViewStyle(listBg, fg, brd);
            res["TextBoxStyle"] = CreateTextBoxStyle(ctrl, fg, brd);
            res["ComboBoxStyle"] = CreateComboBoxStyle(ctrl, fg, brd);
            res["LabelStyle"] = CreateLabelStyle(fg);
            res["MenuStyle"] = CreateMenuStyle(ctrl, fg);
            res["MenuItemStyle"] = CreateMenuItemStyle(ctrl, fg, hov);
            res["DatePickerStyle"] = CreateDatePickerStyle(ctrl, fg, brd);
            res["StackPanelStyle"] = CreateStackPanelStyle(ctrl);
        }

        private Style CreateWindowStyle(SolidColorBrush bg, SolidColorBrush fg)
        {
            var style = new Style(typeof(Window));
            style.Setters.Add(new Setter(Window.BackgroundProperty, bg));
            style.Setters.Add(new Setter(Window.ForegroundProperty, fg));
            style.Setters.Add(new Setter(Window.FontFamilyProperty, new FontFamily("Segoe UI")));
            return style;
        }

        private Style CreateButtonStyle(SolidColorBrush bg, SolidColorBrush fg, SolidColorBrush brd, SolidColorBrush hov, SolidColorBrush press)
        {
            var style = new Style(typeof(Button));
            style.Setters.Add(new Setter(Button.BackgroundProperty, bg));
            style.Setters.Add(new Setter(Button.ForegroundProperty, fg));
            style.Setters.Add(new Setter(Button.BorderBrushProperty, brd));
            style.Setters.Add(new Setter(Button.BorderThicknessProperty, new Thickness(1)));
            style.Setters.Add(new Setter(Button.PaddingProperty, new Thickness(10, 5, 10, 5)));
            style.Setters.Add(new Setter(Button.MarginProperty, new Thickness(5)));

            var mouseOver = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            mouseOver.Setters.Add(new Setter(Button.BackgroundProperty, hov));
            style.Triggers.Add(mouseOver);

            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Button.BackgroundProperty, press));
            style.Triggers.Add(pressed);

            return style;
        }

        private Style CreateListViewStyle(SolidColorBrush bg, SolidColorBrush fg, SolidColorBrush brd)
        {
            var style = new Style(typeof(ListView));
            style.Setters.Add(new Setter(ListView.BackgroundProperty, bg));
            style.Setters.Add(new Setter(ListView.ForegroundProperty, fg));
            style.Setters.Add(new Setter(ListView.BorderBrushProperty, brd));
            style.Setters.Add(new Setter(ListView.BorderThicknessProperty, new Thickness(1)));
            return style;
        }

        private Style CreateTextBoxStyle(SolidColorBrush bg, SolidColorBrush fg, SolidColorBrush brd)
        {
            var style = new Style(typeof(TextBox));
            style.Setters.Add(new Setter(TextBox.BackgroundProperty, bg));
            style.Setters.Add(new Setter(TextBox.ForegroundProperty, fg));
            style.Setters.Add(new Setter(TextBox.BorderBrushProperty, brd));
            style.Setters.Add(new Setter(TextBox.BorderThicknessProperty, new Thickness(1)));
            style.Setters.Add(new Setter(TextBox.PaddingProperty, new Thickness(5)));
            return style;
        }

        private Style CreateComboBoxStyle(SolidColorBrush bg, SolidColorBrush fg, SolidColorBrush brd)
        {
            var style = new Style(typeof(ComboBox));
            style.Setters.Add(new Setter(ComboBox.BackgroundProperty, bg));
            style.Setters.Add(new Setter(ComboBox.ForegroundProperty, fg));
            style.Setters.Add(new Setter(ComboBox.BorderBrushProperty, brd));
            style.Setters.Add(new Setter(ComboBox.BorderThicknessProperty, new Thickness(1)));
            return style;
        }

        private Style CreateLabelStyle(SolidColorBrush fg)
        {
            var style = new Style(typeof(Label));
            style.Setters.Add(new Setter(Label.ForegroundProperty, fg));
            return style;
        }

        private Style CreateMenuStyle(SolidColorBrush bg, SolidColorBrush fg)
        {
            var style = new Style(typeof(Menu));
            style.Setters.Add(new Setter(Menu.BackgroundProperty, bg));
            style.Setters.Add(new Setter(Menu.ForegroundProperty, fg));
            return style;
        }

        private Style CreateMenuItemStyle(SolidColorBrush bg, SolidColorBrush fg, SolidColorBrush hov)
        {
            var style = new Style(typeof(MenuItem));
            style.Setters.Add(new Setter(MenuItem.BackgroundProperty, bg));
            style.Setters.Add(new Setter(MenuItem.ForegroundProperty, fg));
            var mouseOver = new Trigger { Property = MenuItem.IsMouseOverProperty, Value = true };
            mouseOver.Setters.Add(new Setter(MenuItem.BackgroundProperty, hov));
            style.Triggers.Add(mouseOver);
            return style;
        }

        private Style CreateDatePickerStyle(SolidColorBrush bg, SolidColorBrush fg, SolidColorBrush brd)
        {
            var style = new Style(typeof(DatePicker));
            style.Setters.Add(new Setter(DatePicker.BackgroundProperty, bg));
            style.Setters.Add(new Setter(DatePicker.ForegroundProperty, fg));
            style.Setters.Add(new Setter(DatePicker.BorderBrushProperty, brd));
            return style;
        }

        private Style CreateStackPanelStyle(SolidColorBrush bg)
        {
            var style = new Style(typeof(StackPanel));
            style.Setters.Add(new Setter(StackPanel.BackgroundProperty, bg));
            return style;
        }

        private void SaveTheme()
        {
            try
            {
                var settings = new { IsDarkTheme };
                File.WriteAllText(SettingsFile, JsonConvert.SerializeObject(settings, Newtonsoft.Json.Formatting.Indented));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения темы: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadTheme()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    var json = File.ReadAllText(SettingsFile);
                    var settings = JsonConvert.DeserializeObject<dynamic>(json);
                    if (settings?.IsDarkTheme != null)
                        _isDarkTheme = settings.IsDarkTheme;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки темы: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}