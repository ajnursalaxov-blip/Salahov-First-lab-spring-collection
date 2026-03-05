using SalahovLab4.Model;

namespace SalahovLab4.Helper
{
    public class FindPerson
    {
        int id;
        public FindPerson(int id) => this.id = id;
        public bool PersonPredicate(Person person) => person.Id == id;
    }
}