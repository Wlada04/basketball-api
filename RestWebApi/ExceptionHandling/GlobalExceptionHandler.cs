using Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;

namespace RestWebApi.ExceptionHandeling
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            ProblemDetails problemDetails = new ProblemDetails();

            if (exception is NotFoundException notFoundException)
            {
                problemDetails.Title = notFoundException.Title;
                problemDetails.Status = StatusCodes.Status404NotFound;
                problemDetails.Detail = notFoundException.Message;
            }
            else if (exception is ConflictException conflictException)
            {
                problemDetails.Title = "Conflict";
                problemDetails.Status = StatusCodes.Status409Conflict;
                problemDetails.Detail = conflictException.Message;
            }
            else if (exception is ValidationException validationException) {
                problemDetails.Title = "Validation failed";
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Detail = "One or more validation errors occurred.";

                problemDetails.Extensions["errors"] = validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray());
            }
            else if (exception is AuthException authException)
            {
                problemDetails.Title = "Authentication failed";
                problemDetails.Status = StatusCodes.Status401Unauthorized;
                problemDetails.Detail = authException.Message;
            }
            else
            {
                problemDetails.Title = "Internal Server Error";
                problemDetails.Status = StatusCodes.Status500InternalServerError;
                problemDetails.Detail = "An unexpected error occurred.";
            }

            await Results.Problem(problemDetails).ExecuteAsync(httpContext);
            return true;
        }
    }
}
