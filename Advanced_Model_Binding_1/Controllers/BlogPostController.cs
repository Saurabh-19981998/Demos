using Advanced_Model_Binding_1.Model;
using Microsoft.AspNetCore.Mvc;

namespace Advanced_Model_Binding_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlogPostController : Controller
    {
        [HttpPost]
        [Route("create-from-form")]
        public IActionResult CreatePost([FromForm] BlogPost blogPost)
        {
            // Check ModelState to see if the binding was successful
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok($"Successfully created post titled: {blogPost.Title}");
        }
    }
}
