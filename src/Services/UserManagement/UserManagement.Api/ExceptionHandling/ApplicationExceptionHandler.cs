using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using UserManagement.Application.Common.Exceptions;

namespace UserManagement.Api.ExceptionHandling;

public class ApplicationExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = exception switch
        {
            ValidationException validation     => ValidationProblem(validation),
            // Malformed query string / route values or request body JSON.
            BadHttpRequestException badRequest => Problem(badRequest.StatusCode, badRequest.Message),
            NotFoundException                  => Problem(StatusCodes.Status404NotFound, exception.Message),
            ConflictException                  => Problem(StatusCodes.Status409Conflict, exception.Message),
            DbUpdateException 
                    { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } 
                                               => Problem(StatusCodes.Status409Conflict, "Entity already exists"),
            _                                  => null
        };

        if (problem is null)
            return false;

        httpContext.Response.StatusCode = problem.Status!.Value;

        // The writer refuses when Accept rules out JSON; the status code alone is still the right answer then.
        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });

        return true;
    }

    private static ProblemDetails Problem(int status, string detail)
    {
        return new ProblemDetails
        {
            Status = status,
            Detail = detail
        };
    }

    private static HttpValidationProblemDetails ValidationProblem(ValidationException validation)
    {
        var errors = validation.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray());
        
        return new HttpValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest
        };
    }
}
