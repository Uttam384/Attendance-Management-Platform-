using System.Text;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // ---- HEADERS ----
        Console.WriteLine("=== REQUEST HEADERS ===");
        foreach (var header in context.Request.Headers)
        {
            Console.WriteLine($"{header.Key}: {header.Value}");
        }

        // ---- BODY ----
        context.Request.EnableBuffering(); // IMPORTANT

        using var reader = new StreamReader(
            context.Request.Body,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            leaveOpen: true
        );

        var body = await reader.ReadToEndAsync();
        context.Request.Body.Position = 0;

        Console.WriteLine("=== REQUEST BODY ===");
        Console.WriteLine(body);

        await _next(context);
    }
}
