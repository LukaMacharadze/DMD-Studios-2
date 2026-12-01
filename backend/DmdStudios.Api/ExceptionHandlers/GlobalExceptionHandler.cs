using DmdStudios.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.ExceptionHandlers;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            ValidationException =>
                (StatusCodes.Status400BadRequest,
                "Validation failed"),

            BadRequestException =>
                (StatusCodes.Status400BadRequest,
                "Bad request"),

            UnauthorizedException =>
                (StatusCodes.Status401Unauthorized,
                "Unauthorized"),

            ForbiddenException =>
                (StatusCodes.Status403Forbidden,
                "Forbidden"),

            NotFoundException =>
                (StatusCodes.Status404NotFound,
                "Resource not found"),

            ConflictException =>
                (StatusCodes.Status409Conflict,
                "Conflict"),

            _ =>
                (StatusCodes.Status500InternalServerError,
                "Internal server error")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "An unexpected error occurred.");
        }
        else
        {
            _logger.LogWarning(
                "Request failed with status code {StatusCode}",
                statusCode);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,

            Detail = statusCode ==
                StatusCodes.Status500InternalServerError
                ? "An unexpected error occurred."
                : exception is ValidationException
                    ? "One or more validation errors occurred."
                    : exception.Message,

            Instance = httpContext.Request.Path.Value
        };

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        if (exception is ValidationException validationException)
        {
            problemDetails.Extensions["errors"] =
                validationException.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group
                            .Select(error => error.ErrorMessage)
                            .Distinct()
                            .ToArray());
        }

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}