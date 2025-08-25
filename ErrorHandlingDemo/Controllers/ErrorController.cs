using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace 31_AErrorHandlingDemo.Controllers
{
    // This attribute hides the controller's endpoints from OpenAPI/Swagger documentation
    [ApiExplorerSettings(IgnoreApi = true)]
public class ErrorController : ControllerBase
{
    // This is our production error handler
    [Route("/error")]
    public IActionResult HandleError() =>
        Problem();

    // This is our development error handler, which exposes more details
    [Route("/error-development")]
    public IActionResult HandleErrorDevelopment(
        [FromServices] IHostEnvironment hostEnvironment)
    {
        // You should never run this endpoint in production
        if (!hostEnvironment.IsDevelopment())
        {
            return NotFound();
        }

        // Get the exception details from the middleware
        var exceptionHandlerFeature =
            HttpContext.Features.Get<IExceptionHandlerFeature>();

        // Return a ProblemDetails object with the stack trace
        return Problem(
            detail: exceptionHandlerFeature?.Error?.StackTrace,
            title: exceptionHandlerFeature?.Error?.Message);
    }
}
}
}
