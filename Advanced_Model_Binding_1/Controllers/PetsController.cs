using Advanced_Model_Binding_1.Model;
using Microsoft.AspNetCore.Mvc;

namespace Advanced_Model_Binding_1.Controllers
{
    public class PetsController : Controller
    {
        //Create an action that gets value from the url

        // GET api/pets/1?isVaccinated=true
        [HttpGet("{id}")]
        public IActionResult GetPet(int id, [FromQuery] bool isVaccinated)
        {
            // 'id' is automatically bound from the route segment {id}
            // 'isVaccinated' is automatically bound from the query string
            return Ok($"Pet ID: {id}, Is Vaccinated: {isVaccinated}");
        }


        //Request - https://localhost:<port>/api/pets/1?isVaccinated=true


        [HttpPost]
        public IActionResult CreatePet([FromBody] Pet newPet)
        {
            // The entire 'newPet' object is created from the JSON body.
            if (newPet == null)
            {
                return BadRequest("Invalid pet data.");
            }
            // At this point, newPet.Name, newPet.Breed, etc., are all populated.
            return Created("pet", newPet);
        }
    }
}
