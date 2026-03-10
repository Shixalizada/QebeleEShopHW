using Microsoft.AspNetCore.Diagnostics;
using QebeleEShop.Common.GlobalResponse;
using System.Net;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var code = exception switch
        {
            BadRequestException => HttpStatusCode.BadRequest,
            NotFoundException => HttpStatusCode.NotFound,
            _ => HttpStatusCode.InternalServerError
        };

        httpContext.Response.StatusCode = (int)code;
        var response = new { error = exception.Message };

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
        return true;
    }
}