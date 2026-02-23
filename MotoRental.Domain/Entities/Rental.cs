namespace MotoRental.Domain.Entities;

public class Rental : BaseEntity
{
    protected Rental()
    {
    }

    public Rental(string deliveryDriverId, string motorcycleId, DateTime startDate, DateTime endDate,
        DateTime expectedEndDate, int plan, decimal dailyRate)
    {
        Id = Guid.NewGuid().ToString();
        DeliveryDriverId = deliveryDriverId;
        MotorcycleId = motorcycleId;
        StartDate = startDate;
        EndDate = endDate;
        ExpectedEndDate = expectedEndDate;
        Plan = plan;
        DailyRate = dailyRate;
        CreatedAt = DateTime.UtcNow;
    }

    public string Id { get; private set; } = string.Empty;
    public decimal DailyRate { get; private set; }
    public string DeliveryDriverId { get; private set; } = string.Empty;
    public string MotorcycleId { get; private set; } = string.Empty;
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public DateTime ExpectedEndDate { get; private set; }
    public DateTime? ReturnDate { get; private set; }
    public int Plan { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public DeliveryDriver? DeliveryDriver { get; private set; }
    public Motorcycle? Motorcycle { get; private set; }

    public void SetReturnDate(DateTime returnDate)
    {
        ReturnDate = returnDate;
    }
}