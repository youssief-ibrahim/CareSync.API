using Microsoft.AspNetCore.Mvc;

namespace CareSync.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<GlobalExceptionMiddleware> logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            this.next = next;
            this.logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An unexpected error occurred");

                if (context.Response.HasStarted) throw;

                context.Response.Clear();

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                var response = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred.",
                    Instance = context.Request.Path
                };

                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}