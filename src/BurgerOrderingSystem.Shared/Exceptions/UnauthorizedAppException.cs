namespace BurgerOrderingSystem.Shared.Exceptions;

public class UnauthorizedAppException(string message) : AppException(message, 401);
