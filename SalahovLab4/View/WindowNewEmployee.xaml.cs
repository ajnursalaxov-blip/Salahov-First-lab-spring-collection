using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SalahovLab4.ViewModel;
using SalahovLab4.Model;

namespace SalahovLab4.View
{
    public partial class WindowNewEmployee : Window
    {
        
        public ComboBox CbRole => cbRole;

        public WindowNewEmployee()
        {
            InitializeComponent();
            
            Loaded += WindowNewEmployee_Loaded;
        }

        
        private void WindowNewEmployee_Loaded(object sender, RoutedEventArgs e)
        {
            var roleViewModel = new RoleViewModel();
            cbRole.ItemsSource = roleViewModel.ListRole;

            var person = DataContext as PersonDpo;
            if (person != null && !string.IsNullOrEmpty(person.RoleName))
            {
                foreach (Role role in cbRole.Items)
                {
                    if (role.NameRole == person.RoleName)
                    {
                        cbRole.SelectedItem = role;
                        break;
                    }
                }
            }
        }

        
        private void tbBirthday_MouseEnter(object sender, MouseEventArgs e)
        {
            
            ClBirthday.Visibility = Visibility.Visible;
             
        }

        
        private void ClBirthday_LostFocus(object sender, RoutedEventArgs e)
        {
            ClBirthday.Visibility = Visibility.Collapsed;
            
        }

        
        private void BtnSave_Click(object sender, RoutedEventArgs e) => DialogResult = true;
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}