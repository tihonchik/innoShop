using System.Net;
using Microsoft.EntityFrameworkCore;

namespace PresentationLayer.MiddleWares;

public class ExeptionHandllingMiddleWare(RequestDelegate _next)
{

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            HttpStatusCode statusCode = ex switch
            {
                KeyNotFoundException => HttpStatusCode.NotFound,
                DbUpdateException => HttpStatusCode.BadRequest,
                ArgumentException => HttpStatusCode.BadRequest,
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                _ => HttpStatusCode.InternalServerError,

            };

            httpContext.Response.StatusCode = (int)statusCode;
        }
    }

}