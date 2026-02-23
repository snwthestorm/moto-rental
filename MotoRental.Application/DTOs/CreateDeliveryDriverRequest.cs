using System.Text.Json.Serialization;

namespace MotoRental.Application.DTOs;

public record CreateDeliveryDriverRequest
{
    [JsonPropertyName("identificador")] public string Identifier { get; init; } = string.Empty;

    [JsonPropertyName("nome")] public string Name { get; init; } = string.Empty;

    [JsonPropertyName("cnpj")] public string Cnpj { get; init; } = string.Empty;

    [JsonPropertyName("data_nascimento")] public DateTime BirthDate { get; init; }

    [JsonPropertyName("numero_cnh")] public string CnhNumber { get; init; } = string.Empty;

    [JsonPropertyName("tipo_cnh")] public string CnhType { get; init; } = string.Empty;

    [JsonPropertyName("imagem_cnh")] public string CnhImage { get; init; } = string.Empty;
}