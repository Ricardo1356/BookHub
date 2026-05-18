using BL.Services.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace BL.Middlewares;

public class RequestLoggingMiddleware
{
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly RequestDelegate _next;
    private readonly string _source;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger,
        IServiceProvider serviceProvider, string source)
    {
        _next = next;
        _logger = logger;
        _serviceProvider = serviceProvider;
        _source = source;
    }

    public async Task Invoke(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        _logger.LogInformation("[{Source}] Request started: {Method} {Path} | {RemoteIpAddress}",
            _source,
            context.Request.Method,
            context.Request.Path,
            context.Connection.RemoteIpAddress);

        var requestLog = new RequestLog
        {
            Method = context.Request.Method,
            Path = context.Request.Path.Value ?? string.Empty,
            RemoteIpAddress = context.Connection.RemoteIpAddress?.ToString(),
            UserAgent = context.Request.Headers.UserAgent.FirstOrDefault(),
            QueryString = context.Request.QueryString.Value,
            ContentType = context.Request.ContentType,
            RequestBodySize = context.Request.ContentLength,
            Source = _source
        };

        await _next(context);

        stopwatch.Stop();

        requestLog.StatusCode = context.Response.StatusCode;
        requestLog.DurationMs = (long)stopwatch.ElapsedMilliseconds;
        requestLog.ResponseContentType = context.Response.ContentType;
        requestLog.ResponseBodySize = context.Response.ContentLength;

        _logger.LogInformation("[{Source}] Request completed: {Method} {Path} | {StatusCode} | {Duration}ms",
            _source,
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);

        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var logService = scope.ServiceProvider.GetRequiredService<ILogService>();
                await logService.SaveRequestLog(requestLog);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save request log to database");
            }
        });
    }
}