using webAPI_Practis.Data.Entities;
using webAPI_Practis.Data.Repos.Interfaces;

namespace webAPI_Practis.Data.Repos
{
    public class PersonRepo : IPersonRepo
    {
        private readonly PersonContext _usercontext;

        public PersonRepo(PersonContext context)
        {
            _usercontext = context;
        }

        public void CreatPerson(Person person)
        {
            _usercontext.Add(person);
            _usercontext.SaveChanges();
        }

        public bool DeletePerson(int id)
        {
            var person = _usercontext.Persons.Find(id);
            if (person == null)
                return false;

            _usercontext.Persons.Remove(person);
            _usercontext.SaveChanges();
            return true;
        }

        public List<Person> GetAllPerson()
        {
            
            return _usercontext.Persons.ToList();
        }

        public Person GetPersonById(int id)
        {
            var person = _usercontext.Persons.FirstOrDefault(p => p.PersonId == id);
            return person;
        }

        public bool UpdatePerson(Person person)
        {
            var existing = _usercontext.Persons.Find(person.PersonId);
            if(existing != null)
            {
                existing.FirstName = person.FirstName;
                existing.LastName = person.LastName;
                existing.Email = person.Email;
                existing.Phone = person.Phone;

                _usercontext.SaveChanges();
                return true;
            }
            
            return false;
        }


    }
}
