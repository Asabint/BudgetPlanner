// BudgetScenario хранит исходные данные пользователя.

namespace BudgetPlanner.Scripts.Models;

public class BudgetScenario
{
    public Funds Funds
    {
        get;
        private set
        {
            ArgumentNullException.ThrowIfNull(value);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value.Accounts.Count, nameof(value));
            field = value;
        }
    }
    public List<Income> Incomes
    {
        get;
        private set
        {
            ArgumentNullException.ThrowIfNull(value);
            field = value;
        }
    }
    public List<Expense> Expenses
    {
        get;
        private set
        {
            ArgumentNullException.ThrowIfNull(value);
            field = value;
        }
    }
    public FinancialAccount DefaultAccount
    {
        get;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            if (!Funds.Accounts.Exists(ac => ac.Id == value.Id))
            {
                throw new ArgumentException("Этот счет не был добавлен в список Funds", nameof(value));
            }
            field = value;
        }
    }
    public DateOnly StartDate
    {
        get;
        private set;
    }
    public DateOnly EndDate
    {
        get;
        private set;

    }

    public BudgetScenario(
        Funds funds,
        List<Income> incomes,
        List<Expense> expenses,
        FinancialAccount account,
        DateOnly startDate,
        DateOnly endDate)
    {
        Funds = funds;
        Incomes = incomes;
        Expenses = expenses;
        DefaultAccount = account;
        StartDate = startDate;
        EndDate = endDate;
        if (startDate > endDate)
        {
            throw new ArgumentOutOfRangeException("Начало расчетного периода должно быть раньше его окончания", nameof(endDate));
        }
    }
}
