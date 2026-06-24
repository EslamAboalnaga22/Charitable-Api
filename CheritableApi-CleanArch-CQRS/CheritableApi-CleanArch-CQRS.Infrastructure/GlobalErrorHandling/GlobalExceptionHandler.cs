using Castle.Core.Logging;
using CheritableApi_CleanArch_CQRS.Application.Behaviors.ErrorHandling;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CheritableApi_CleanArch_CQRS.Infrastructure.GlobalErrorHandling
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> logger = logger;

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(exception, "An unhandled exception occurred.");

            var (statusCode, title, detail, extensions) = exception switch
            {
                CustromValidationException valEx => (
                    StatusCodes.Status400BadRequest,
                    "Validation Error",
                    valEx.Message,
                    new Dictionary<string, object?> { { "errors", valEx.Errors } }),

                FluentValidation.ValidationException fluentEx => (
                     StatusCodes.Status400BadRequest,
                    "Validation Error",
                    "حدث خطأ في التحقق من البيانات.",
                    fluentEx.Errors
                        .GroupBy(x => x.PropertyName)
                        .ToDictionary(g => g.Key, g => (object?)g.Select(x => x.ErrorMessage).ToArray())),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    "حدث خطأ داخلي في الخادم، يرجى مراجعة الدعم الفني برمز التتبع.",
                    null)
            };

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Type = $"https://httpstatuses.com/{statusCode}",
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

            if (extensions != null)
            {
                foreach (var ext in extensions)
                {
                    problemDetails.Extensions.Add(ext.Key, ext.Value);
                }
            }

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
