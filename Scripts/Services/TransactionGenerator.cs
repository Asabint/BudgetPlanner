// TransactionGenerator создаёт список транзакций.

using BudgetPlanner.Scripts.Enums;
using BudgetPlanner.Scripts.Models;

namespace BudgetPlanner.Scripts.Services;

public class TransactionGenerator
{
    public List<Transaction> Generate(BudgetScenario scenario)
    {
        var generation = new List<Transaction>();
        
        foreach (var income in scenario.Incomes)
        {
            if (income.StartDate > scenario.EndDate) continue;
            if (income.EndDate.HasValue && income.EndDate < scenario.StartDate) continue;

            DateOnly firstDate = income.StartDate >= scenario.StartDate ? income.StartDate : scenario.StartDate;

            DateOnly lastDate = (income.EndDate.HasValue && income.EndDate <= scenario.EndDate) ? income.EndDate.Value : scenario.EndDate;

            SwitchIncomes(income, generation, firstDate, lastDate);
        }

        foreach (var expense in scenario.Expenses)
        {
            if (expense.StartDate > scenario.EndDate) continue;
            if (expense.EndDate.HasValue && expense.EndDate < scenario.StartDate) continue;

            DateOnly firstDate = expense.StartDate >= scenario.StartDate ? expense.StartDate : scenario.StartDate;

            DateOnly lastDate = (expense.EndDate.HasValue && expense.EndDate <= scenario.EndDate) ? expense.EndDate.Value : scenario.EndDate;

            SwitchExpenses(expense, generation, firstDate, lastDate, scenario);
        }

        return generation
            .OrderBy(t => t.Date)
            .ThenBy(t => t.Type == TransactionType.Expense ? 0 : 1)
            .ToList();
    }

    private void SwitchExpenses(Expense expense, List<Transaction> generation, DateOnly firstDate, DateOnly lastDate, BudgetScenario scenario)
    {
        switch (expense.Frequency)
        {
            case FinancialFrequency.Once:
                {
                    if (firstDate > expense.StartDate) break;
                    var tr = ExpenseTransaction(expense, firstDate, expense.Amount, scenario);
                    generation.Add(tr);
                    break;
                }
            case FinancialFrequency.Weekly:
                {
                    var d = expense.StartDate;
                    while (d < firstDate)
                    {
                        d = d.AddDays(7);
                    }

                    for (DateOnly date = d; date <= lastDate; date = date.AddDays(7))
                    {
                        var tr = ExpenseTransaction(expense, date, expense.Amount, scenario);
                        generation.Add(tr);
                    }
                    break;
                }
            case FinancialFrequency.BiWeekly:
                {
                    var d = expense.StartDate;
                    while (d < firstDate)
                    {
                        d = d.AddDays(14);
                    }

                    for (DateOnly date = d; date <= lastDate; date = date.AddDays(14))
                    {
                        var tr = ExpenseTransaction(expense, date, expense.Amount, scenario);
                        generation.Add(tr);
                    }
                    break;
                }
            case FinancialFrequency.Monthly:
                {
                    int originalDay = expense.StartDate.Day;

                    for (DateOnly date = firstDate; date <= lastDate; date = date.AddDays(1))
                    {
                        if (date >= expense.StartDate && date.Day == Math.Min(originalDay, DateTime.DaysInMonth(date.Year, date.Month)))
                        {
                            var tr = ExpenseTransaction(expense, date, expense.Amount, scenario);
                            generation.Add(tr);
                        }
                    }
                    break;
                }
            default:
                {
                    break;
                }
        }
    }

    private void SwitchIncomes(Income income, List<Transaction> generation, DateOnly firstDate, DateOnly lastDate)
    {
        switch (income.Frequency)
        {
            case FinancialFrequency.Once:
                {
                    if (firstDate > income.StartDate) break;
                    var tr = IncomeTransaction(income, firstDate, income.Amount);
                    generation.Add(tr);
                    break;
                }
            case FinancialFrequency.Weekly:
                {
                    var d = income.StartDate;
                    while(d < firstDate)
                    {
                        d = d.AddDays(7);
                    }

                    for (DateOnly date = d; date <= lastDate; date = date.AddDays(7))
                    {
                        var tr = IncomeTransaction(income, date, income.Amount);
                        generation.Add(tr);
                    }
                    break;
                }
            case FinancialFrequency.BiWeekly:
                {
                    var d = income.StartDate;
                    while (d < firstDate)
                    {
                        d = d.AddDays(14);
                    }

                    for (DateOnly date = d; date <= lastDate; date = date.AddDays(14))
                    {
                        var tr = IncomeTransaction(income, date, income.Amount);
                        generation.Add(tr);
                    }
                    break;
                }
            case FinancialFrequency.Monthly:
                {
                    int originalDay = income.StartDate.Day;

                    for (DateOnly date = firstDate; date <= lastDate; date = date.AddDays(1))
                    {
                        if (date >= income.StartDate && date.Day == Math.Min(originalDay, DateTime.DaysInMonth(date.Year, date.Month)))
                        {
                            var tr = IncomeTransaction(income, date, income.Amount);
                            generation.Add(tr);
                        }
                    }
                    break;
                }
            default:
                {
                    break;
                }
        }
    }

    private Transaction IncomeTransaction(Income income, DateOnly date, decimal amount)
    {
        return new Transaction(date, amount, TransactionType.Income, income.Name, false, income.Account);
    }
    private Transaction ExpenseTransaction(Expense expense, DateOnly date, decimal amount, BudgetScenario scenario)
    {
        return new Transaction(date, amount, TransactionType.Expense, expense.Name, expense.IsMandatory, expense.Account ?? scenario.DefaultAccount);
    }
}
