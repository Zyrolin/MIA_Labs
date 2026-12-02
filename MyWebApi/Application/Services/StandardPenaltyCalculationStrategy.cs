using MyWebApi.Entities;
using MyWebApi.Interfaces;

namespace MyWebApi.Services;

public class StandardPenaltyCalculationStrategy : IPenaltyCalculationStrategy
{
    public decimal CalculateOverdueFee(GearItem item, int overdueDays)
    {
        if (overdueDays <= 0 || item is null)
            return 0m;

        return item.DailyRate * 2 * overdueDays;
    }

    public decimal CalculateDamageFee(GearItem item, GearConditionStatus condition)
    {
        if (item is null)
            return 0m;

        return condition switch
        {
            GearConditionStatus.Broken => item.ReplacementValue / 2,
            GearConditionStatus.CanNotBeUsed => item.ReplacementValue,
            _ => 0m
        };
    }

    public decimal CalculateItemTotalPenalty(GearItem item, int overdueDays, GearConditionStatus condition)
    {
        return CalculateOverdueFee(item, overdueDays) + CalculateDamageFee(item, condition);
    }
}
