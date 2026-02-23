using System.Text.Json.Serialization;

namespace MotoRental.Application.DTOs;

public record RentalResponse
{
    [JsonPropertyName("identificador")] public string Identifier { get; init; } = string.Empty;

    [JsonPropertyName("valor_diaria")] public decimal DailyRate { get; init; }

    [JsonPropertyName("entregador_id")] public string DeliveryDriverId { get; init; } = string.Empty;

    [JsonPropertyName("moto_id")] public string MotorcycleId { get; init; } = string.Empty;

    [JsonPropertyName("data_inicio")] public DateTime StartDate { get; init; }

    [JsonPropertyName("data_termino")] public DateTime EndDate { get; init; }

    [JsonPropertyName("data_previsao_termino")]
    public DateTime ExpectedEndDate { get; init; }

    [JsonPropertyName("data_devolucao")] public DateTime? ReturnDate { get; init; }
}