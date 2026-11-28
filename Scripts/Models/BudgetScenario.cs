namespace BudgetPlanner.Scripts.Models;

public class BudgetScenario
{
    public required Funds Funds { get; set; }
    public required List<Income> Incomes { get; set; }
    public required List<Expense> Expenses { get; set; }
    public required FinancialAccount DefaultAccount { get; set; }
    public required DateOnly StartDate {  get; set; }
    public required DateOnly EndDate {  get; set; }
}
