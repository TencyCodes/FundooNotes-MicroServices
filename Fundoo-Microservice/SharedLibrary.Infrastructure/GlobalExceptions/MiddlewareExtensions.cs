using Microsoft.AspNetCore.Builder;

namespace SharedLibrary.Infrastructure.GlobalExceptions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalExceptionMiddleware>();
    }
}