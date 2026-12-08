using Microsoft.AspNetCore.Mvc.Filters;
using RecipeBook.Exception.ExceptionBase;
using System.Net;

namespace RecipeBook.API.Filters;

public sealed class ExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ErrorOnValidationException) 
        {
            context.HttpContext.Response.StatusCode = (int) HttpStatusCode.BadRequest;
        }
    }
}
