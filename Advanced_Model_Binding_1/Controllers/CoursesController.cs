using Microsoft.AspNetCore.Mvc;

namespace Advanced_Model_Binding_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : Controller
    {
        //Accept the lost if integer IDs

        [HttpPost]
        public IActionResult EnrollStudents(int[] selectedCourses)
        {
            // the selectedcourses array will automatically be populated
            // from form data or query string

            string courseList = string.Join(", ", selectedCourses);

            return Ok(courseList);
        }
    }
}
