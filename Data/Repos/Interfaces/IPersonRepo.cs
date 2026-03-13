using webAPI_Practis.Data.Entities;

namespace webAPI_Practis.Data.Repos.Interfaces
{
    public interface IPersonRepo
    {
        List<Person> GetAllPerson();
        Person GetPersonById(int id);

        void CreatPerson(Person person);

        bool UpdatePerson(Person person);

        bool DeletePerson(int id);

    }
}
