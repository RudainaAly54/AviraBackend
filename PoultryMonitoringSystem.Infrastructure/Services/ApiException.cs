namespace PoultryMonitoringSystem.Infrastructure.Services;

public class ApiException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;

    public static ApiException NotFound(string what) => new(404, $"{what} not found.");
    public static ApiException BadRequest(string message) => new(400, message);
    public static ApiException Conflict(string message) => new(409, message);
}