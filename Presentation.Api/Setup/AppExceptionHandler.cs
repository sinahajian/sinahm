using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SinaHM.Application.Common.Exceptions;

namespace SinaHM.Presentation.Api.Setup;

/// <summary>Turns application exceptions into ProblemDetails responses (400/401/404/409). Anything else stays a 500.</summary>
internal sealed class AppExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            NotFoundException => (StatusCodes.Status404NotFound, "Not found"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (0, string.Empty),
        };

        if (status == 0)
            return false;

        ProblemDetails problem = exception is ValidationException validation
            ? new HttpValidationProblemDetails(new Dictionary<string, string[]>(validation.Errors))
            : new ProblemDetails();

        problem.Status = status;
        problem.Title = title;
        problem.Detail = exception.Message;

        httpContext.Response.StatusCode = status;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }
}
