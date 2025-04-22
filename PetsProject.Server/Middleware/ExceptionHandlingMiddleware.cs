using Newtonsoft.Json;
using PetsProject.Core.Exceptions;
using PetsProject.Exceptions;
using PetsProject.Server.Dto;
using System.Net;

namespace PetsProject.Server.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred.");
                context.Response.ContentType = "application/json";
                int statusCode = 500;
                string message = "Internal Server Error";

                if (ex is AppException appEx)
                {
                    statusCode = appEx.StatusCode;
                    message = appEx.Message;
                }

                context.Response.StatusCode = statusCode;
                var response = new ApiResponse<string>(null, message, false);

                await context.Response.WriteAsync(JsonConvert.SerializeObject(response));
            }
        }
    }
}
