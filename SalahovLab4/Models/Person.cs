using SalahovLab4.ViewModel;

namespace SalahovLab4.Model
{
    public class Person
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Birthday { get; set; }

        public Person() { }

        public Person(int id, int roleId, string firstName, string lastName, string birthday)
        {
            Id = id; RoleId = roleId; FirstName = firstName; LastName = lastName; Birthday = birthday;
        }

        public Person CopyFromPersonDPO(PersonDpo personDpo)
        {
            Id = personDpo.Id;
            FirstName = personDpo.FirstName;
            LastName = personDpo.LastName;
            Birthday = personDpo.Birthday?.ToString("dd.MM.yyyy") ?? "";
            RoleId = 0;

            var roleViewModel = new RoleViewModel();
            foreach (var role in roleViewModel.ListRole)
                if (role.NameRole == personDpo.RoleName) { RoleId = role.Id; break; }
            return this;
        }
    }
}