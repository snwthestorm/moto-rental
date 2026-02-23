using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Events;

public record MotorcycleRegisteredEvent(string MotorcycleId, string Model, string LicensePlate, int Year) : DomainEvent;