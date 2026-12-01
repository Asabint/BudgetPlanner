namespace BudgetPlanner.Scripts.Models;

public class CalculationResult
{
    public List<PaymentAllocation> Allocations { get; } 
    public Dictionary<Guid, decimal> FinalBalances { get; }
    public List<Deficit> Deficits { get; }

    public CalculationResult(
        List<PaymentAllocation> allocations,
        Dictionary<Guid, decimal> finalBalances,
        List<Deficit> deficits)
    {
        Allocations = allocations;
        FinalBalances = finalBalances;
        Deficits = deficits;
    }
}
