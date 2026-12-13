namespace GovBalance.Domain.Exceptions;

public abstract class GovBalanceException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public class DomainValidationException(string message) : GovBalanceException(message, 400);

public class NotFoundException(string message) : GovBalanceException(message, 404);

public class ConflictException(string message) : GovBalanceException(message, 409);

public class ForbiddenScopeException(string message) : GovBalanceException(message, 403);
