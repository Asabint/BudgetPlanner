namespace BudgetPlanner.Scripts.Models;

public class PaymentAllocation
{
    public Guid AccountId { get; }
    public Guid TransactionId { get; }
    public decimal Amount { get; }

    public PaymentAllocation(Guid accountId, Guid transactionId, decimal amount)
    {
        AccountId = accountId;
        TransactionId = transactionId;
        Amount = amount;
    }
}
