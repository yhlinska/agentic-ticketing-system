namespace TicketingSystem.Application.Common;

public class ValidationAppException(string message) : Exception(message);

public class ConflictAppException(string message) : Exception(message);

public class NotFoundAppException(string message) : Exception(message);

public class UnauthorizedAppException(string message) : Exception(message);

public class ForbiddenAppException(string message) : Exception(message);
