namespace BudgetPlanner.Scripts.Models;

public class BudgetScenario
{
    required public Funds AllFunds { get; set; }
    required public List<Income> Incomes { get; set; }
    required public List<Expense> Expenses { get; set; }

    required public FinancialAccount defaultAccount;
}
