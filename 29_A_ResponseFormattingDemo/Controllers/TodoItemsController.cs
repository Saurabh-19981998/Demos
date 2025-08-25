using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _29_A_ResponseFormattingDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public class TodoItemsController : ControllerBase
    {
        private static readonly List<TodoItem> _todoItems = new List<TodoItem>
        {
            new TodoItem { Id = 1, Name = "Learn C#", IsComplete = true },
            new TodoItem { Id = 2, Name = "Build an API", IsComplete = false },
            new TodoItem { Id = 3, Name = "Deploy to Azure", IsComplete = false }
        };

        //get: api/TodoItems
        [HttpGet]
        public IActionResult Get()
        {
            // ok helper method, returns 200 ok status and perform content negotiation
            return Ok(_todoItems);
        }

        [HttpPut]
        public IActionResult Update(int id, [FromBody] string value)
        {
            bool itemmNotFound = true;
            if (itemmNotFound) return NotFound();
            return NoContent();
        }
    }
}
