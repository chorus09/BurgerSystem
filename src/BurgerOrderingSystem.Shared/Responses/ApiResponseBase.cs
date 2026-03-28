namespace BurgerOrderingSystem.Shared.Responses;

public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new();

    public static ApiResponse Ok(string message = "Request completed successfully.") =>
        new() { Success = true, Message = message };

    public static ApiResponse Fail(string message, params string[] errors) =>
        new() { Success = false, Message = message, Errors = errors.ToList() };
}
