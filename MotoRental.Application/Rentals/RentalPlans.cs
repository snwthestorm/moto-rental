using System.Collections.Frozen;
using MotoRental.Domain.Rentals;

namespace MotoRental.Application.Rentals;

public static class RentalPlans
{
    private static readonly FrozenDictionary<int, RentalPlan> Plans =
        new[]
        {
            new RentalPlan(7, 30m, 0.20m, 50m),
            new RentalPlan(15, 28m, 0.40m, 50m),
            new RentalPlan(30, 22m, 0m, 50m),
            new RentalPlan(45, 20m, 0m, 50m),
            new RentalPlan(50, 18m, 0m, 50m)
        }.ToFrozenDictionary(p => p.DurationDays);

    public static RentalPlan Get(int durationDays)
    {
        return !Plans.TryGetValue(durationDays, out var plan)
            ? throw new ArgumentException($"Invalid rental plan: {durationDays} days")
            : plan;
    }

    public static bool Exists(int durationDays)
    {
        return Plans.ContainsKey(durationDays);
    }
}