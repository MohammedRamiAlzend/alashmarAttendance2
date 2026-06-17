namespace AttendanceSystem.Domain.Exceptions;

public class DomainException(string message) : Exception(message);
public sealed class NotFoundException(string entity, object id) : DomainException($"{entity} with id '{id}' was not found.");
public sealed class ConflictException(string message) : DomainException(message);
