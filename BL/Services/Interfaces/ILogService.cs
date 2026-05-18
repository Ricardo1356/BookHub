using DAL.Models;

namespace BL.Services.Interfaces;

public interface ILogService
{
    Task SaveRequestLog(RequestLog requestLog);
}