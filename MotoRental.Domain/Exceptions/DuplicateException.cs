namespace MotoRental.Domain.Exceptions;

public class DuplicateException(string message) : DomainException(message);