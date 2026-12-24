using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Infrastructure.Services;

namespace PoultryMonitoringSystem.API.Infrastructure;

public class ApiExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            ApiException e => (e.Status, e.Message),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } }
                => (409, "A record with the same unique value already exists."),
            _ => (0, "")
        };
        if (status == 0) return false;

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = title }, ct);
        return true;
    }
}