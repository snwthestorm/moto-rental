using MotoRental.Domain.Exceptions;

namespace MotoRental.Domain.Rentals;

public sealed class RentalPricingService
{
    public static decimal Calculate(RentalPlan plan, DateTime startDate, DateTime expectedEndDate, DateTime returnDate)
    {
        var start = startDate.Date;
        var expected = expectedEndDate.Date;
        var returned = returnDate.Date;

        if (returned < start)
            throw new DomainException("Invalid return date");

        if (returned < expected)
        {
               var usedDays = (returned - start).Days;
            var unusedDays = (expected - returned).Days;

            return usedDays * plan.DailyRate +
                   unusedDays * plan.DailyRate * plan.EarlyReturnPenaltyRate;
        }

        if (returned <= expected) return plan.DurationDays * plan.DailyRate;

        var extraDays = (returned - expected).Days;

        return plan.DurationDays * plan.DailyRate + extraDays * plan.ExtraDailyFee;
    }
}