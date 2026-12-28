using EmployeeApplication.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EmployeeApi.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        public GlobalExceptionMiddleware(RequestDelegate requestDelegate)
        {
            _requestDelegate = requestDelegate;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _requestDelegate(httpContext);
            }
            catch(Exception ex)
            {
                httpContext.Response.ContentType = "application/json";

                httpContext.Response.StatusCode = ex switch
                {
                    BusinessException => StatusCodes.Status404NotFound,
                    _ => StatusCodes.Status500InternalServerError
                };

                var response = new
                {
                    StatusCode = httpContext.Response.StatusCode,
                    Message = ex.Message
                };

                await httpContext.Response.WriteAsync(
                    JsonSerializer.Serialize(response));
            }
        }
    }
}
