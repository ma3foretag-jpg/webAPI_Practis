using Microsoft.EntityFrameworkCore;
using webAPI_Practis.Data.Entities;

namespace webAPI_Practis.Data
{
    public class PersonContext : DbContext
    {
        public PersonContext(DbContextOptions options) : base(options)
        {

        }

        public virtual DbSet<Person> Persons {  get; set; }
    }
}
