using System.Net;
using GameShop.WebApi.Common.Exceptions.Base;
using GameShop.WebApi.Common.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GameShop.WebApi.Common.Middlewares;

public class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;

    
    public ExceptionHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IWebHostEnvironment env, ILogger<ExceptionHandlerMiddleware> logger)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            await HandleException(context, ex, env);
        }
    }

    private static async Task HandleException(HttpContext context, Exception ex, IWebHostEnvironment env)
    {
        var statusCode = HttpStatusCode.InternalServerError;
        var errorCode = "UNKNOWN_EXCEPTION";
        var message = "Неизвестная ошибка";
        if (ex is BaseApiException baseApiException)
        {
            statusCode = baseApiException.StatusCode;
            errorCode = baseApiException.ErrorCode;
            message = baseApiException.Message;
        }

        var stackTrace = string.Empty;
        if (env.IsDevelopment()
            || env.IsCompose())
        {
            stackTrace = ex.StackTrace;
        }

        var exceptionResponse =
            new
            {
                Message = message,
                ErrorCode = errorCode,
                StackTrace = stackTrace,
            };

        context.Response.StatusCode = statusCode.GetHashCode();
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(exceptionResponse);
    }
}