namespace MotoRental.Domain.Entities;

public class Motorcycle2024Notification : BaseEntity
{
    protected Motorcycle2024Notification()
    {
    }

    public Motorcycle2024Notification(string motorcycleId, int year, string model, string licensePlate)
    {
        Id = Guid.NewGuid().ToString();
        MotorcycleId = motorcycleId;
        Year = year;
        Model = model;
        LicensePlate = licensePlate;
        NotifiedAt = DateTime.UtcNow;
    }

    public string Id { get; private set; } = string.Empty;
    public string MotorcycleId { get; private set; } = string.Empty;
    public int Year { get; private set; }
    public string Model { get; private set; } = string.Empty;
    public string LicensePlate { get; private set; } = string.Empty;
    public DateTime NotifiedAt { get; private set; }
}