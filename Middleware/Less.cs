using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using dotless.Core;

public class LessMiddleware
{
    private readonly RequestDelegate _next;

    public LessMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        if (context.Request.Path.Value.StartsWith("/Styles/") && context.Request.Path.Value.EndsWith(".less"))
        {
            var filePath = Path.Combine("wwwroot", context.Request.Path.Value.TrimStart('/'));
            if (File.Exists(filePath))
            {
                var lessContent = await File.ReadAllTextAsync(filePath);
                var cssContent = Less.Parse(lessContent);
                context.Response.ContentType = "text/css";
                await context.Response.WriteAsync(cssContent);
                return;
            }
        }

        await _next(context);
    }
}
