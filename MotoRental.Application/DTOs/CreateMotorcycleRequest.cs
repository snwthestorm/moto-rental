using System.Text.Json.Serialization;

namespace MotoRental.Application.DTOs;

public record CreateMotorcycleRequest
{
    [JsonPropertyName("identificador")] public string Identifier { get; init; } = string.Empty;

    [JsonPropertyName("ano")] public int Year { get; init; }

    [JsonPropertyName("modelo")] public string Model { get; init; } = string.Empty;

    [JsonPropertyName("placa")] public string LicensePlate { get; init; } = string.Empty;
}