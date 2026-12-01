// BudgetCalculator обрабатывает транзакции и распределяет платежи.

using BudgetPlanner.Scripts.Models;

namespace BudgetPlanner.Scripts.Services;

public class BudgetCalculator
{
    public CalculationResult Calculate(
        BudgetScenario scenario,
        List<Transaction> transactions)
    {
        throw new NotImplementedException();
    }

    private Dictionary<Guid, decimal> InitializeBalances(BudgetScenario scenario)
    {
        return scenario.Funds.Accounts.ToDictionary(
            account => account.Id,
            account => account.Balance);
    }

    private void ProcessIncome(Transaction transaction, Dictionary<Guid, decimal> balances)
    {
        balances[transaction.Account.Id] += transaction.Amount;
    }

    private decimal ProcessExpense(Transaction transaction, Dictionary<Guid, decimal> balances, BudgetScenario scenario)
    {
        decimal remainingAmount = transaction.Amount;

        var keySorted =  balances
            .OrderBy(b => b.Key != transaction.Account.Id)
            .ThenByDescending(b => b.Value)
            .ToList();

        foreach (var key in keySorted)
        {
            if (remainingAmount <= 0) break;
            if (balances[key.Key] >= remainingAmount)
            {
                balances[key.Key] -= remainingAmount;
                remainingAmount = 0;
            }

            else
            {
                remainingAmount -= balances[key.Key];
                balances[key.Key] = 0;
            }
        }
        return remainingAmount;
        
    }
}
