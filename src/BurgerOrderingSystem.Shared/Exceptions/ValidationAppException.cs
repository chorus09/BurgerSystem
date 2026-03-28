namespace BurgerOrderingSystem.Shared.Exceptions;

public class ValidationAppException(string message, IEnumerable<string> errors) : AppException(message, 400, errors);
