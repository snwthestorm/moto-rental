using MotoRental.Domain.Enums;

namespace MotoRental.Domain.Entities;

public class DeliveryDriver
{
    protected DeliveryDriver()
    {
    }

    public DeliveryDriver(string id, string name, string cnpj, DateTime birthDate, string cnhNumber, CnhType cnhType,
        string? cnhImagePath = null)
    {
        Id = id;
        Name = name;
        Cnpj = cnpj;
        BirthDate = birthDate;
        CnhNumber = cnhNumber;
        CnhType = cnhType;
        CnhImagePath = cnhImagePath;
        CreatedAt = DateTime.UtcNow;
    }

    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Cnpj { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; }
    public string CnhNumber { get; private set; } = string.Empty;
    public CnhType CnhType { get; }
    public string? CnhImagePath { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public void UpdateCnhImage(string imagePath)
    {
        CnhImagePath = imagePath;
    }

    public bool CanRent()
    {
        return CnhType is CnhType.A or CnhType.AB;
    }
}