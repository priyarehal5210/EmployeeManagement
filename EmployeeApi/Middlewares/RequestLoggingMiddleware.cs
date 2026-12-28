using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EmployeeApi.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        public RequestLoggingMiddleware(RequestDelegate requestDelegate)
        {
            _requestDelegate = requestDelegate;
        }
        public async Task Invoke(HttpContext httpContext)
        {
            var stopwatch = Stopwatch.StartNew();

            await _requestDelegate(httpContext);

            stopwatch.Stop();

            var method = httpContext.Request.Method;
            var path = httpContext.Request.Path;
            var statusCode = httpContext.Response.StatusCode;
            var executionTime = stopwatch.ElapsedMilliseconds;

            Console.WriteLine($"HTTP Method: {method}");
            Console.WriteLine($"URL: {path}");
            Console.WriteLine($"Status Code: {statusCode}");
            Console.WriteLine($"Execution Time: {executionTime} ms");
        }
    }
}
