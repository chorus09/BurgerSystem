namespace BurgerOrderingSystem.Shared.Exceptions;

public class AppException : Exception
{
    public int StatusCode { get; }
    public IReadOnlyCollection<string> Errors { get; }

    public AppException(string message, int statusCode = 400, IEnumerable<string>? errors = null) : base(message)
    {
        StatusCode = statusCode;
        Errors = errors?.ToArray() ?? Array.Empty<string>();
    }
}
