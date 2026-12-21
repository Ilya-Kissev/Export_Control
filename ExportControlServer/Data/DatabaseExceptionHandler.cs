using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ExportControlServer.Business;

namespace ExportControlServer.Data;

public sealed class DatabaseExceptionHandler(ILogger<DatabaseExceptionHandler> logger,
    IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not (MySqlException or DatabaseUnavailableException or BusinessException))
            return false;
        int status = exception is BusinessException business ? business.Status
            : exception is MySqlException sql ? sql.Number switch
            { 1062 or 1451 or 1452 => 409, 1205 or 1213 => 409, 1264 or 1366 or 1406 or 1644 => 400, _ => 503 } : 503;
        if (status == 503) logger.LogError(exception, "Database operation failed. Trace: {TraceId}", context.TraceIdentifier);
        context.Response.StatusCode = status;
        await problems.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = exception is BusinessException known ? known.Message : status == 409
                    ? "Запись связана с другими данными, уже существует или изменяется другим пользователем. Обновите список и повторите операцию."
                    : status == 400 ? "Проверьте значения полей и связанные записи." : "База данных временно недоступна."
            }
        });
        return true;
    }
}
