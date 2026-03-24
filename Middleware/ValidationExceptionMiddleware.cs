using Microsoft.AspNetCore.Http;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Middleware
{
    public class ValidationExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ValidationExceptionMiddleware(RequestDelegate next)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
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

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            string result;
            int statusCode;

            if (exception is ValidationException validationException)
            {
                context.Response.ContentType = "application/json";
                statusCode = StatusCodes.Status400BadRequest;

                result = JsonSerializer.Serialize(new
                {
                    error = validationException.Message,
                    details = validationException.Errors
                });
            }
            else
            {
                context.Response.ContentType = "application/json";
                statusCode = StatusCodes.Status500InternalServerError;

                result = JsonSerializer.Serialize(new
                {
                    error = "An unexpected error occurred."
                });
            }

            context.Response.StatusCode = statusCode;
            return context.Response.WriteAsync(result);
        }
    }

    public class ValidationException : Exception
    {
        public string[] Errors { get; }

        public ValidationException(string message, string[] errors) : base(message)
        {
            Errors = errors;
        }
    }
}
