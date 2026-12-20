using System.Net;
using System.Text.Json;

namespace Atapovich_Practica17.Middleware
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

        /// <summary>
        /// обработать запрос и перехватить возможные исключения
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// сформировать стандартный ответ об ошибке
        /// </summary>
        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var (status, title, detail) = ex switch
            {
                KeyNotFoundException => (HttpStatusCode.NotFound, "Not Found", ex.Message),
                ArgumentException => (HttpStatusCode.BadRequest, "Bad Request", ex.Message),
                _ => (HttpStatusCode.InternalServerError, "Internal Server Error", "Внутренняя ошибка сервера")
            };

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = (int)status;

            var problem = new
            {
                title,
                status = (int)status,
                detail,
                instance = context.Request.Path.Value,
                traceId = context.TraceIdentifier
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}
