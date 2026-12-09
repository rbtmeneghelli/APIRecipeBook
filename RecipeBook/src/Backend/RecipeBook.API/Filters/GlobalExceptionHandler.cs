using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RecipeBook.Exception;
using RecipeBook.Exception.ExceptionBase;

namespace RecipeBook.API.Filters;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, System.Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = new ProblemDetails();

        _logger.LogError(
            exception,
            "Erro não tratado na API. Path: {Path}",
            httpContext.Request.Path);

        if (exception is ErrorOnValidationException errorOnValidationException)
        {
            problemDetails.Status = StatusCodes.Status400BadRequest;
            problemDetails.Title = "BadRequest";
            problemDetails.Detail = string.Join(", ", errorOnValidationException.GetErrorMessages());
            problemDetails.Instance = httpContext.Request.Path;
        }
        else
        {
            problemDetails.Status = StatusCodes.Status500InternalServerError;
            problemDetails.Title = "Internal Error";
            problemDetails.Detail = ResourceMessagesException.UNKNOWNERROR;
            problemDetails.Instance = httpContext.Request.Path;
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}