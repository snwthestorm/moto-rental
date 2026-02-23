using System.Text.Json.Serialization;

namespace MotoRental.Application.DTOs;

public record MessageResponse
{
    [JsonPropertyName("mensagem")] public string Message { get; init; } = string.Empty;
}