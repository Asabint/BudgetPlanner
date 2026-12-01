using BudgetPlanner.Scripts.Enums;

namespace BudgetPlanner.Scripts.Models;

public class Transaction
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public DateOnly Date
    {
        get;
        set
        {
            field = value;
        }
    }

    public decimal Amount
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }

    public TransactionType Type
    {
        get;
        set
        {
            if (!Enum.IsDefined(typeof(TransactionType), value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            field = value;
        }
    }

    public string Name { get; set; } = string.Empty;

    public bool IsMandatory { get; set; }

    public FinancialAccount Account { get; set; }

    public Transaction(
        DateOnly date, 
        decimal amount, 
        TransactionType type, 
        string name, 
        bool isMandatory, 
        FinancialAccount account)
    {
        Date = date;
        Amount = amount;
        Type = type;
        Name = name;
        IsMandatory = isMandatory;
        Account = account;
    }
}
