using Advanced_Model_Binding_1.Model;
using Microsoft.AspNetCore.Mvc;

namespace Advanced_Model_Binding_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstrctorsContoller : ControllerBase
    {
        // Get api/instructors/data?instructor.id=1&instructor.firstName=John
        // Get api/instructors/data?instructor.id=1&firstName=John
        [HttpPost("data")]
        public IActionResult GetData(Instructor instructor)
        {
            return Ok(instructor);
        }

        [HttpPost]
        public IActionResult Create(
             Instructor newInstructor)
        {
            return Ok(newInstructor);
        }
    }
}
