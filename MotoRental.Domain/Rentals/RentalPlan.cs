namespace MotoRental.Domain.Rentals;

public sealed record RentalPlan(
    int DurationDays,
    decimal DailyRate,
    decimal EarlyReturnPenaltyRate,
    decimal ExtraDailyFee);