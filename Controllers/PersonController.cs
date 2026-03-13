using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webAPI_Practis.Data.Entities;
using webAPI_Practis.Data.Repos;
using webAPI_Practis.Data.Repos.Interfaces;

namespace webAPI_Practis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {

        private readonly IPersonRepo _personRepo;

        public PersonController(IPersonRepo personRepo)
        {
            _personRepo = personRepo;
        }

        [HttpGet]
        public IActionResult GetAllPersons()
        {
            return Ok(_personRepo.GetAllPerson());
        }

        [HttpGet("{id}")]
        public IActionResult GetPersnoByID(int id)
        {
            if(id <= 0)
            {
                return BadRequest("Invalid ID");
            }

            var person = _personRepo.GetPersonById(id);
            if(person == null) 
                return NotFound();


            return Ok(person);
        }

        [HttpPost]
        public IActionResult CreatPerson([FromBody]Person person)
        {
            if(person == null) 
                return BadRequest();

            _personRepo.CreatPerson(person);

            return CreatedAtAction(nameof(GetPersnoByID), 
                new { id = person.PersonId }, person);
        }

        [HttpPut("{id}")]
        public IActionResult UpdatePerson(int id, Person person)
        {
            if(id != person.PersonId)
            {
                return BadRequest(new { Message = "ID i URL och body matchar inte." });
            }

           var update = _personRepo.UpdatePerson(person);
            if (!update)
                return NotFound(new { Message = $"Person med id {id} hittades inte." });


            return NoContent();
        }


        [HttpDelete("{id}")]
        public IActionResult DeletePerson(int id) 
        { 
           var deleted = _personRepo.DeletePerson(id);
            if(!deleted)
            {
                return NotFound(new { Message = $"Person med id {id} hittades inte." });
            }

            return NoContent();
        }
    }
}
