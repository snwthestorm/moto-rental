using MotoRental.Domain.Events;

namespace MotoRental.Domain.Entities;

public class Motorcycle : BaseEntity
{
    protected Motorcycle()
    {
    }

    public Motorcycle(string id, int year, string model, string licensePlate)
    {
        Id = id;
        Year = year;
        Model = model;
        LicensePlate = licensePlate;
        CreatedAt = DateTime.UtcNow;
        AddDomainEvent(new MotorcycleRegisteredEvent(Id, Model, LicensePlate, Year));
    }

    public string Id { get; } = string.Empty;
    public int Year { get; }
    public string Model { get; } = string.Empty;
    public string LicensePlate { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public void UpdateLicensePlate(string newLicensePlate)
    {
        LicensePlate = newLicensePlate;
    }
}