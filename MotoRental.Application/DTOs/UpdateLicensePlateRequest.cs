using System.Text.Json.Serialization;

namespace MotoRental.Application.DTOs;

public record UpdateLicensePlateRequest
{
    [JsonPropertyName("placa")] public string LicensePlate { get; init; } = string.Empty;
}