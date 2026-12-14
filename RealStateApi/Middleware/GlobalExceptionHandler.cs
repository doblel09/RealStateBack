using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RealStateApp.Core.Application.Exceptions;
using System.Net;

namespace RealStateApi.Middleware
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger = logger;

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int status;
            string title;
            string detail = exception.Message;

            switch (exception)
            {
                case ApiException e:
                    (status, title) = e.ErrorCode switch
                    {
                        (int)HttpStatusCode.BadRequest => ((int)HttpStatusCode.BadRequest, "Bad request"),
                        (int)HttpStatusCode.Unauthorized => ((int)HttpStatusCode.Unauthorized, "Unauthorized"),
                        (int)HttpStatusCode.Forbidden => ((int)HttpStatusCode.Forbidden, "Forbidden"),
                        (int)HttpStatusCode.NotFound => ((int)HttpStatusCode.NotFound, "Not found"),
                        (int)HttpStatusCode.NoContent => ((int)HttpStatusCode.NoContent, "No content"),
                        _ => ((int)HttpStatusCode.InternalServerError, "Internal server error")
                    };
                    break;
                case KeyNotFoundException:
                    (status, title) = ((int)HttpStatusCode.NotFound, "Not found");
                    break;
                case ValidationException e:
                    (status, title) = ((int)HttpStatusCode.BadRequest, "Bad request");
                    detail = string.Join(", ", e.Errors);
                    break;
                default:
                    (status, title) = ((int)HttpStatusCode.InternalServerError, "Internal server error");
                    break;
            }

            httpContext.Response.StatusCode = status;

            // A 204 response must not have a body.
            if (status == (int)HttpStatusCode.NoContent)
            {
                return true;
            }

            // Don't leak internal exception messages to clients.
            if (status == (int)HttpStatusCode.InternalServerError)
            {
                _logger.LogError(exception, "Unhandled exception");
                detail = "An unexpected error occurred.";
            }

            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            }, cancellationToken);

            return true;
        }
    }
}
