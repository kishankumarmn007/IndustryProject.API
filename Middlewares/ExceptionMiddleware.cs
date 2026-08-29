using System.Net;
using System.Text.Json;
using IndustryProject.Exceptions;

namespace IndustryProject.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            int statusCode = (int)HttpStatusCode.InternalServerError;
            string message = "An unexpected error occurred.";

            if (exception is BusinessException be)
            {
                statusCode = be.StatusCode;
                message = be.Message;
            }
            else
            {
                // non-business exceptions: log full details
                _logger.LogError(exception, "Unhandled exception");
                message = exception.Message;
            }

            var response = new { status = statusCode, error = message };
            var payload = JsonSerializer.Serialize(response);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(payload);
        }
    }
}
