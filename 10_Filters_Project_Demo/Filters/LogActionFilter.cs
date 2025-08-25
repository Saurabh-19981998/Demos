using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace _10_Filters_Project_Demo.Filters
{
    public class LogActionFilter : IAsyncActionFilter
    {
        private readonly ILogger<LogActionFilter> _logger;

        public LogActionFilter(ILogger<LogActionFilter> logger, int i)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var controllerName = context.Controller.GetType().Name;
            var actionName = context.ActionDescriptor.DisplayName;

            _logger.LogInformation($"Before Action] Execting: {controllerName}.{actionName} at {DateTime.Now}");

            var resultContext = next.Invoke();
            // Code after await next.Invoke() runs after the action method returns
            if (resultContext.Exception == null)
            {
                _logger.LogInformation($"[After Action] Executed: {controllerName}.{actionName} - Result: {resultContext.Result?.GetType().Name ?? "NoResult"} at {DateTime.Now:HH:mm:ss.fff}");
                Debug.WriteLine($"[After Action] Executed: {controllerName}.{actionName} - Result: {resultContext.Result?.GetType().Name ?? "NoResult"} at {DateTime.Now:HH:mm:ss.fff}");
            }
            else
            {
                _logger.LogError(resultContext.Exception, $"[After Action] Exception in: {controllerName}.{actionName}");
                Debug.WriteLine($"[After Action] Exception in: {controllerName}.{actionName}: {resultContext.Exception.Message}");
            }
        }
    }
}
