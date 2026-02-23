using System.Text.Json.Serialization;

namespace MotoRental.Application.DTOs;

public record ReturnMotorcycleRequest
{
    [JsonPropertyName("data_devolucao")] public DateTime ReturnDate { get; init; }
}