using System.Text.Json.Serialization;

namespace MotoRental.Application.DTOs;

public record UpdateCnhImageRequest
{
    [JsonPropertyName("imagem_cnh")] public string CnhImage { get; init; } = string.Empty;
}