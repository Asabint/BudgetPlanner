namespace BudgetPlanner.Scripts.Models;

public class DebitCard
{
    public string Name { get; set; } = "Debit";
    public Guid AccountId { get; set; }
    public decimal Balance {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }
}
