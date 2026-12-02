using MyWebApi.Entities;

namespace MyWebApi.Interfaces;

public interface IPenaltyCalculationStrategy
{
    decimal CalculateOverdueFee(GearItem item, int overdueDays);
    decimal CalculateDamageFee(GearItem item, GearConditionStatus condition);
    decimal CalculateItemTotalPenalty(GearItem item, int overdueDays, GearConditionStatus condition);
}
