using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Digital_Banking_System.Middlewars
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;


        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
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
                _logger.LogError(
                    ex,
                    "Unhandled exception occurred");


                if (context.Response.HasStarted)
                {
                    throw;
                }


                context.Response.StatusCode =
                    StatusCodes.Status500InternalServerError;

                context.Response.ContentType =
                    "application/json";


                await context.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Something went wrong",
                    statusCode = 500
                });
            }
        }
    }
}