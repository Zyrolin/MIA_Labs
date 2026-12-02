using MyWebApi.Entities;
using MyWebApi.Interfaces;

namespace MyWebApi.Services;

public class LoyalCustomerPenaltyCalculationStrategy : IPenaltyCalculationStrategy
{
    public decimal CalculateOverdueFee(GearItem item, int overdueDays)
    {
        if (overdueDays <= 1 || item is null)
            return 0m;

        return item.DailyRate * 1.5m * (overdueDays - 1);
    }

    public decimal CalculateDamageFee(GearItem item, GearConditionStatus condition)
    {
        if (item is null)
            return 0m;

        return condition switch
        {
            GearConditionStatus.Broken => item.ReplacementValue * 0.3m,
            GearConditionStatus.CanNotBeUsed => item.ReplacementValue * 0.8m,
            _ => 0m
        };
    }

    public decimal CalculateItemTotalPenalty(GearItem item, int overdueDays, GearConditionStatus condition)
    {
        return CalculateOverdueFee(item, overdueDays) + CalculateDamageFee(item, condition);
    }
}
