namespace SharedLibrary.Infrastructure.GlobalExceptions;

// Standard error response returned to clients
// Keeps error format consistent across all services
public class ApiErrorResponse
{
    public string Message { get; set; } = string.Empty; // User-friendly message
    public string? Details { get; set; }                // Optional debug info
    public int StatusCode { get; set; }                 // HTTP status code
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}