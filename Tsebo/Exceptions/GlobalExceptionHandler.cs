using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Tsebo.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            this.logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int statusCode;
            string description;
            string details;

            switch (exception) {
                case ResourceNotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    description = "Resource Not Found";
                    details = exception.Message;
                    break;

                case DuplicateResourceException:
                    statusCode = StatusCodes.Status409Conflict;
                    description = "Duplicate Resource";
                    details = exception.Message;
                    break;
                default:
                    logger.LogError(exception, "Encountered an unhandled exception.");
                    return false;
            }

            ProblemDetails problemDetails = new ProblemDetails();
            problemDetails.Status = statusCode;
            problemDetails.Detail = details;
            problemDetails.Title = description;
            problemDetails.Instance = httpContext.Request.Path;

            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
