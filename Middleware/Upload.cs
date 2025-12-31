using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

public class FileUploadMiddleware
{
    private readonly RequestDelegate _next;
    private readonly long maxFileSize = 15 * 1024 * 1024; // 15MB limit
    private readonly string[] allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };

    public FileUploadMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/upload") &&
            context.Request.Method.Equals("POST", StringComparison.OrdinalIgnoreCase))
        {
            var form = await context.Request.ReadFormAsync();
            var file = form.Files["file"];
            var username = form["username"].ToString().Trim(); // Get username from request

            if (file == null || file.Length == 0 || string.IsNullOrWhiteSpace(username))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Invalid file or missing username.");
                return;
            }

            // Validate file size
            if (file.Length > maxFileSize)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("File is too large. Maximum size allowed is 15MB.");
                return;
            }

            // Validate file type
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(fileExtension))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Invalid file type. Only JPG, JPEG, PNG, and GIF are allowed.");
                return;
            }

            var uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");

            // Ensure the directory exists
            if (!Directory.Exists(uploadsFolderPath))
                Directory.CreateDirectory(uploadsFolderPath);

            // Generate the file name
            var fileName = $"{username}{fileExtension}";
            var filePath = Path.Combine(uploadsFolderPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync($"{{ \"message\": \"File uploaded successfully\", \"filePath\": \"/Uploads/{fileName}\" }}");

            return;
        }

        await _next(context); // Continue middleware pipeline
    }
}
