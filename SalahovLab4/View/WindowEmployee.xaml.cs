using System.Windows;
using SalahovLab4.ViewModel;

namespace SalahovLab4.View
{
    public partial class WindowEmployee : Window
    {
        public WindowEmployee()
        {
            InitializeComponent();
            DataContext = new PersonViewModel();
            
        }
    }
}