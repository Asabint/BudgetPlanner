namespace BudgetPlanner.Scripts.Models;

public class Deficit
{
    public string? Name { get; } = string.Empty;
    public Guid TransactionId { get; }
    public decimal Amount { get; }
    public DateOnly Date { get; }

    public Deficit(Guid transactionId, decimal amount, DateOnly date, string? name)
    {
        TransactionId = transactionId;
        Amount = amount;
        Date = date;
        Name = name;
    }
}
