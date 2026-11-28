using BudgetPlanner.Scripts.Enums;

namespace BudgetPlanner.Scripts.Models;

public class Expense
{
    public string Name { get; set; } = string.Empty;

    public decimal Amount
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }
    public FinancialFrequency Frequency
    {
        get;
        set
        {
            if (!Enum.IsDefined(typeof(FinancialFrequency), value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
                
            field = value;
            
            if (value == FinancialFrequency.Once)
            {
                EndDate = null;
            }
        }
    }

    public DateOnly StartDate
    {
        get;
        set
        {
            if (value == default)
            {
                throw new ArgumentOutOfRangeException(nameof(StartDate));
            }
            if (EndDate.HasValue && value > EndDate.Value)
            {
                throw new ArgumentOutOfRangeException(nameof(StartDate));
            }
            field = value;
        }
    }

    public DateOnly? EndDate
    {
        get;
        set
        {
            if (Frequency == FinancialFrequency.Once)
            {
                field = null;
                return;
            }
            if (value.HasValue && value.Value < StartDate)
            {
                throw new ArgumentOutOfRangeException(nameof(EndDate));
            }
            field = value;
        }
    }

    public bool IsMandatory { get; set; }

    public FinancialAccount? Account {  get; set; }

    public Expense(
        decimal amount,
        FinancialFrequency frequency,
        DateOnly startDate,
        DateOnly? endDate = null,
        bool isMandatory = false,
        string name = "",
        FinancialAccount? account = null)
    {
        Name = name;
        Amount = amount;
        Frequency = frequency;
        StartDate = startDate;
        EndDate = endDate;
        IsMandatory = isMandatory;
        Account = account;
    }
}
