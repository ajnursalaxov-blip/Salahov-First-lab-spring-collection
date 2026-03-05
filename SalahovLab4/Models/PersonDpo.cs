using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SalahovLab4.ViewModel;

namespace SalahovLab4.Model
{
    public class PersonDpo : INotifyPropertyChanged
    {
        private string _roleName;
        private string _firstName;
        private string _lastName;
        private DateTime? _birthday;

        public int Id { get; set; }
        public string RoleName { get => _roleName; set { _roleName = value; OnPropertyChanged(); } }
        public string FirstName { get => _firstName; set { _firstName = value; OnPropertyChanged(); } }
        public string LastName { get => _lastName; set { _lastName = value; OnPropertyChanged(); } }
        public DateTime? Birthday { get => _birthday; set { _birthday = value; OnPropertyChanged(); } }

        public PersonDpo() { }

        public PersonDpo(int id, string roleName, string firstName, string lastName, DateTime? birthday)
        {
            Id = id; RoleName = roleName; FirstName = firstName; LastName = lastName; Birthday = birthday;
        }

        public PersonDpo ShallowCopy() => (PersonDpo)MemberwiseClone();

        public PersonDpo CopyFromPerson(Person person)
        {
            var vmRole = new RoleViewModel();
            string role = "Не определена";
            foreach (var r in vmRole.ListRole)
                if (r.Id == person.RoleId) { role = r.NameRole; break; }

            Id = person.Id;
            RoleName = role;
            FirstName = person.FirstName;
            LastName = person.LastName;
            Birthday = DateTime.TryParse(person.Birthday, out DateTime dt) ? dt : (DateTime?)null;
            return this;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}