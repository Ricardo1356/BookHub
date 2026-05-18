using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using BL.Services.Interfaces;

namespace BL.Services;

public class LogService : ILogService
{
    private readonly IDbContextFactory<LogDBContext> _logContextFactory;

    public LogService(IDbContextFactory<LogDBContext> logContextFactory)
    {
        _logContextFactory = logContextFactory;
    }

    public async Task SaveRequestLog(RequestLog requestLog)
    {
        try
        {
            await using var context = await _logContextFactory.CreateDbContextAsync();
            context.RequestLogs.Add(requestLog);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to save request log: {ex.Message}");
        }
    }
}