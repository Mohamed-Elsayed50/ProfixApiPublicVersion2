using ProfixApi.Dtos.Shared;
using ProfixApi.Enums;
using ProfixApi.Exceptions;
using System.Net;
using System.Text.Json;

namespace ProfixApi.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;


    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;

    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception ex)
    {


        HttpStatusCode statusCode;
        string message = ex.Message;
        switch (ex)
        {
            case ValidationException:
                statusCode = HttpStatusCode.UnprocessableEntity; // 422
                break;

            case NotFoundException:
                statusCode = HttpStatusCode.NotFound; // 404
                break;

            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized; // 401
                break;

            case ForbiddenException:
                statusCode = HttpStatusCode.Forbidden; // 403
                break;

            case ExistsException:
                statusCode = HttpStatusCode.Conflict; // 409
                break;

            case BusinessException:
                statusCode = HttpStatusCode.BadRequest; // 400
                break;

            case CannotDeleteException:
                statusCode = HttpStatusCode.BadRequest; // 400
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError; // 500
                message = "An unexpected error occurred," + ex.Message;
                break;
        }

        var response = new ResponseDto<object>
        {
            Status = (ResponseStatusEnum)(int)statusCode,
            Message = message,
            Data = null
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
