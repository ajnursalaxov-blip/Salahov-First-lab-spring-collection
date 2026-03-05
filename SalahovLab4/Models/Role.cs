using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SalahovLab4.Model
{
    public class Role : INotifyPropertyChanged
    {
        private int id;
        private string nameRole;

        public int Id
        {
            get => id;
            set { id = value; OnPropertyChanged(); }
        }

        public string NameRole
        {
            get => nameRole;
            set { nameRole = value; OnPropertyChanged(); }
        }

        public Role ShallowCopy() => (Role)MemberwiseClone();

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string prop = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}