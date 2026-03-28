using System.Net;
using System.Text.Json;
using BurgerOrderingSystem.Shared.Exceptions;
using BurgerOrderingSystem.Shared.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace BurgerOrderingSystem.Shared.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception occurred for {Path}", context.Request.Path);
            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = exception switch
        {
            AppException appExceptionn => new ApiResponse
            {
                Success = false,
                Message = appExceptionn.Message,
                Errors = appExceptionn.Errors.ToList()
            },
            _ => new ApiResponse
            {
                Success = false,
                Message = "An unexpected error occurred.",
                Errors = new List<string>()
            }
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = exception is AppException appException
            ? appException.StatusCode
            : (int)HttpStatusCode.InternalServerError;

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
