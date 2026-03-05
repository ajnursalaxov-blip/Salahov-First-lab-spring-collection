using SalahovLab4.Model;

namespace SalahovLab4.Helper
{
    public class FindRole
    {
        int id;
        public FindRole(int id) => this.id = id;
        public bool RolePredicate(Role role) => role.Id == id;
    }
}