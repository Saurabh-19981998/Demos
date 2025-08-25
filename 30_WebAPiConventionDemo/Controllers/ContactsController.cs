using _30_WebAPiConventionDemo.Conventions;
using _30_WebAPiConventionDemo.Data;
using _30_WebAPiConventionDemo.Models;
using Microsoft.AspNetCore.Mvc;

[assembly: ApiConventionType(typeof(DefaultApiConventions))] //option 3 : ApiConventionType (On assembly) 
namespace _30_WebAPiConventionDemo.Controllers
{
    [ApiController]
    //[ApiConventionType(typeof(DefaultApiConventions))] //Option 2: ApiConventionTypeAttribute (Per Controller)
    [ApiConventionType(typeof(MyApiConventions))] //option 4 : Custom Convention
    [Route("api/[controller]")] // /api/Contacts
    public class ContactsController : ControllerBase
    {
        private readonly ContactStore _contacts;

        public ContactsController(ContactStore contacts)
        {
            _contacts = contacts;
        }

        // GET api/contacts
        [HttpGet]
        public ActionResult<IEnumerable<Contact>> Get()
        {
            return Ok(_contacts.GetAll());
        }

        // GET api/contacts/{id}
        [HttpGet("{id}")]
        public ActionResult<Contact> Get(string id)
        {
            var contact = _contacts.Get(id);
            if (contact == null)
            {
                return NotFound();
            }
            return Ok(contact);
        }

        // POST api/contacts
        [HttpPost]
        public IActionResult Post([FromBody] Contact contact)
        {
            _contacts.Add(contact);
            // Return 201 CreatedAtAction when a new resource is created
            return CreatedAtAction(nameof(Get), new { id = contact.Id }, contact);
        }

        // PUT api/contacts/{id}
        [HttpPut("{id}")]
        //[ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Put))] //Option 1: ApiConventionMethodAttribute (Most Specific: Per Action)
        public IActionResult Put(string id, [FromBody] Contact contact)
        {
            if (id != contact.Id)
            {
                return BadRequest(); // IDs in route and body don't match
            }

            var updated = _contacts.Update(contact);
            if (!updated)
            {
                return NotFound(); // Contact to update not found
            }
            return NoContent(); // 204 No Content for successful update with no new resource
        }

        // DELETE api/contacts/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var deleted = _contacts.Delete(id);
            if (!deleted)
            {
                return NotFound(); // Contact to delete not found
            }
            return NoContent(); // 204 No Content for successful deletion
        }
    }
}
