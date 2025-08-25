using _29_FormatresponsesDemo.Data;
using _29_FormatresponsesDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace _29_FormatresponsesDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Base route: /api/TodoItems
    [FormatFilter]
    public class TodoItemController : Controller
    {
        private readonly TodoItemStore _todoItemStore;

        public TodoItemController(TodoItemStore todoItemStore)
        {
            _todoItemStore = todoItemStore;
        }

        // --- Format-Specific Action Results ---

        // Returns JSON using Ok() helper (default behavior)
        // Statement from document: "By default, the built-in helper method ControllerBase.Ok returns JSON-formatted data"
        [HttpGet("json-default")] // GET /api/TodoItems/json-default
        public IActionResult GetDefaultJson()
        {
            // This uses the default JSON formatter
            return Ok(_todoItemStore.GetList());
        }

        // Returns plain text using ContentResult and Content() helper
        // Statement from document: "To return plain text formatted data, use ContentResult and the Content helper"
        [HttpGet("version")] // GET /api/TodoItems/version
        public ContentResult GetVersion()
        {
            // This explicitly returns plain text
            return Content("v1.0.0", "text/plain"); // Explicitly set Content-Type header
        }

        // Returns JSON using JsonResult (explicitly)
        [HttpGet("json-explicit")] // GET /api/TodoItems/json-explicit
        public JsonResult GetExplicitJson()
        {
            // You can explicitly return JsonResult
            return new JsonResult(_todoItemStore.GetList());
        }

        // Returning a POCO directly for content negotiation
        // Statement from document: "The following example returns an object type:"
        [HttpGet("poco/{id}")] // GET /api/TodoItems/poco/{id}
        //[ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status200OK)] // Success
        [ProducesResponseType(StatusCodes.Status404NotFound)] // Not Found
        [ProducesResponseType(StatusCodes.Status400BadRequest)] // Bad Request (e.g., invalid ID format)
        public TodoItem? GetByIdPoco(long id)
                {
                    // If todo is null, returns 204 No Content by default.
                    // If todo is not null, returns 200 OK with the todo object, formatted via content negotiation.
                    return _todoItemStore.GetById(id);
                }

        [HttpPost("validate-model")] // POST /api/TodoItems/validate-model
        public IActionResult ValidateModel([FromBody] SampleModel model)
        {
            // [ApiController] will automatically handle ModelState.IsValid check
            // and return ValidationProblemDetails if invalid.
            if (!ModelState.IsValid)
            {
                // You can explicitly return it, but [ApiController] does this automatically
                return BadRequest(ModelState);
            }
            return Ok($"Model is valid. Value: {model.Value}");
        }

        [HttpGet("error")] // GET /api/TodoItems/error
        public IActionResult GetProblemDetailsError()
        {
            // Calling Problem() creates a ProblemDetails response
            return Problem("Something went wrong with this specific request.", statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
