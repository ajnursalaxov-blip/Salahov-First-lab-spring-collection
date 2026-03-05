using System.Windows;
using SalahovLab4.ViewModel;

namespace SalahovLab4.View
{
    public partial class WindowRole : Window
    {
        public WindowRole()
        {
            InitializeComponent();
            DataContext = new RoleViewModel();
        }
    }
}