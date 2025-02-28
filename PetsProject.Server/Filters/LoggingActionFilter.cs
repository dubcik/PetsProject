using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace PetsProject.Server.Filters
{
    public class LoggingActionFilter : IActionFilter
    {
        private readonly ILogger<LoggingActionFilter> _logger;
        private readonly Stopwatch _stopwatch;

        public LoggingActionFilter(ILogger<LoggingActionFilter> logger)
        {
            _logger = logger;
            _stopwatch = new Stopwatch();
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch.Restart();
            _logger.LogInformation($"Starting request {context.ActionDescriptor.DisplayName}");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();
            _logger.LogInformation($"Finished request {context.ActionDescriptor.DisplayName} in {_stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
