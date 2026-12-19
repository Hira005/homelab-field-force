using System.Text.Json;
using System.Text.Json.Serialization;

namespace HomeLab.Api.Middleware;

/// <summary>Throw this from a service to send a clean error to the client.</summary>
public class AppException : Exception
{
    public int StatusCode { get; }
    public Dictionary<string, string[]>? Errors { get; }

    public AppException(int statusCode, string message, Dictionary<string, string[]>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = errors;
    }
}

/// <summary>The one error shape every endpoint uses (see docs/api-list.md).</summary>
public record ErrorResponse(
    int Status,
    string Title,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    Dictionary<string, string[]>? Errors = null)
{
    public static string ToCamel(string name) =>
        string.IsNullOrEmpty(name) ? name : char.ToLowerInvariant(name[0]) + name.Substring(1);
}

public static class ErrorResponseWriter
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static async Task WriteAsync(
        HttpResponse response, int status, string title, Dictionary<string, string[]>? errors = null)
    {
        if (response.HasStarted) return;

        response.StatusCode = status;
        response.ContentType = "application/json";
        await response.WriteAsync(JsonSerializer.Serialize(new ErrorResponse(status, title, errors), JsonOptions));
    }
}

/// <summary>Catches every error so no stack trace ever reaches the browser.</summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            await ErrorResponseWriter.WriteAsync(context.Response, ex.StatusCode, ex.Message, ex.Errors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);
            await ErrorResponseWriter.WriteAsync(context.Response, 500, "Something went wrong on the server");
        }
    }
}
