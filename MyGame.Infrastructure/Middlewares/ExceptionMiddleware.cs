using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MyGame.Infrastructure.Exceptions;
using MyGame.Infrastructure.Responses;
using System.Text.Json;

namespace MyGame.Infrastructure.Middlewares;

public class ExceptionMiddleware(ILogger<ExceptionMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (ConflictException ex)
        {
            await WriteResult(ex, context, StatusCodes.Status409Conflict, new ConflictExceptionResponseMessage
            {
                EntityId = ex.Id,
                EntityName = ex.Name,
                Message = ex.Message
            });
        }
        catch (UnauthorizedException ex)
        {
            await WriteResult(ex, context, StatusCodes.Status401Unauthorized, new ExceptionResponseMessage
            {
                Message = "Unauthorized"
            });
        }
        catch (NotFoundException ex)
        {
            await WriteResult(ex, context, StatusCodes.Status404NotFound, new NotFoundExceptionResponseMessage
            {
                Message = "Not found",
                EntityId = ex.EntityId
            });
        }
        catch (Exception ex)
        {
            await WriteResult(ex, context, StatusCodes.Status500InternalServerError, new ExceptionResponseMessage
            {
                Message = "An unexpected error occurred"
            });
        }
    }

    private async Task WriteResult(Exception ex, HttpContext context, int statusCode, ExceptionResponseMessage message)
    {
        logger.LogError(ex, "An error occurred with {@Reference}", message.Reference);

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(message));
    }
}
