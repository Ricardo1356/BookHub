namespace WebAPI.Middlewares;

public class TokenAuthenticationMiddleware
{
    private const string HardcodedToken = "TodoHardcodedToken123";
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;
    private readonly RequestDelegate _next;

    public TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        string? token = context.Request.Headers.Authorization;

        if (!string.IsNullOrEmpty(token) && token.Equals(HardcodedToken, StringComparison.OrdinalIgnoreCase))
        {
            // Token is valid, allow access to the requested resource
            await _next(context);
        }
        else
        {
            // Token is invalid, deny access
            _logger.LogWarning("Unauthorized access attempted.");
            context.Response.StatusCode = 401;
        }
    }
}