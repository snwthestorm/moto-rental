namespace MotoRental.Domain.Exceptions;

public class NotFoundException(string message) : DomainException(message);