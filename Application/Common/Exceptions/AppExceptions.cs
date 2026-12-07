namespace SinaHM.Application.Common.Exceptions;

/// <summary>Base class for errors the API should turn into a 4xx response.</summary>
public abstract class AppException(string message) : Exception(message);

/// <summary>→ 404 Not Found.</summary>
public sealed class NotFoundException(string entityName, object key)
    : AppException($"{entityName} '{key}' was not found.");

/// <summary>→ 409 Conflict (e.g. slug already used, language still in use).</summary>
public sealed class ConflictException(string message) : AppException(message);

/// <summary>→ 400 Bad Request. <see cref="Errors"/> maps field name → messages.</summary>
public sealed class ValidationException(IReadOnlyDictionary<string, string[]> errors)
    : AppException("One or more validation errors occurred.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}

/// <summary>→ 401 Unauthorized (e.g. wrong user name or password).</summary>
public sealed class UnauthorizedException(string message) : AppException(message);
