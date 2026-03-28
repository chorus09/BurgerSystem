namespace BurgerOrderingSystem.Shared.Exceptions;

public class NotFoundException(string message) : AppException(message, 404);
