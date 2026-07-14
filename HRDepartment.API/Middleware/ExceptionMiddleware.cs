using System.Text.Json;
using HRDepartment.Application.Common;

namespace HRDepartment.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        //catch (Exception ex)
        //{
        //    context.Response.StatusCode = 500;
        //    context.Response.ContentType = "application/json";

        //    var response = new ApiResponse<string>
        //    {
        //        Success = false,
        //        Message = ex.Message
        //    };

        //    await context.Response.WriteAsync(
        //        JsonSerializer.Serialize(response));
        //}

        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                Success = false,
                Message = ex.Message,
                InnerException = ex.InnerException?.Message,
                StackTrace = ex.StackTrace
            });
        }
    }
}