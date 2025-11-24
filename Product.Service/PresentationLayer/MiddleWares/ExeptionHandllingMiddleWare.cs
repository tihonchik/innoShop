using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using Product.Service.PresentationLayer.Dtos;

namespace Product.Service.PresentationLayer.MiddleWares;

public class ExeptionHandllingMiddleWare(RequestDelegate _next, ILogger<ExeptionHandllingMiddleWare> _logger)
{

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            (HttpStatusCode statusCode, string message) = ex switch
            {
                KeyNotFoundException => (HttpStatusCode.NotFound, "Resource not found"),
                DbUpdateException => (HttpStatusCode.BadRequest, "The specified entity does not exist"),
                ArgumentException => (HttpStatusCode.BadRequest, "Bad argument"),
                UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Unauthorized"),
                _ => (HttpStatusCode.InternalServerError, "Internal Server Error")

            };

            httpContext.Response.StatusCode = statusCode;

            await HandleExeptionAsync(httpContext, statusCode, ex.Message, message);
        }
    }

    public async Task HandleExeptionAsync(HttpContext httpContext, HttpStatusCode statusCode, string exMessage, string message)
    {
        _logger.LogError(exMessage);

        HttpResponse response = httpContext.Response;

        response.StatusCode = (int)statusCode;
        response.ContentType = "application/json";

        ErrorDto errorDto = new ErrorDto
        {
            Message = message,
            StatusCode = statusCode
        };

        await response.s
    }

}