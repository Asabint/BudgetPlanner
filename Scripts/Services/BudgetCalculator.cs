// BudgetCalculator обрабатывает транзакции и распределяет платежи.

using BudgetPlanner.Scripts.Enums;
using BudgetPlanner.Scripts.Models;

namespace BudgetPlanner.Scripts.Services;

public class BudgetCalculator
{
    public CalculationResult Calculate(
        BudgetScenario scenario,
        List<Transaction> transactions)
    {
        Dictionary<Guid, decimal> balances = InitializeBalances(scenario);
        List<PaymentAllocation> allocations = InitializeAllocations();
        List<Deficit> deficits = new();

        foreach (var transaction in transactions)
        {
            if (transaction.Type == TransactionType.Income)
            {
                ProcessIncome(transaction, balances);
            }
            else if (transaction.Type == TransactionType.Expense)
            {
                decimal deficit = ProcessExpense(transaction, balances, allocations);
                if (deficit > 0)
                {
                    deficits.Add(new Deficit(transaction.Id, deficit, transaction.Date, transaction.Name));
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(transaction.Type));
            }
        }
        
        return new CalculationResult(allocations, balances, deficits);
    }

    private List<PaymentAllocation> InitializeAllocations()
    {
        return new List<PaymentAllocation>();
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

    private decimal ProcessExpense(Transaction transaction, Dictionary<Guid, decimal> balances, List<PaymentAllocation> allocations)
    {
        decimal remainingAmount = transaction.Amount;

        var keySorted =  balances
            .OrderBy(b => b.Key != transaction.Account.Id)
            .ThenByDescending(b => b.Value)
            .ToList();

        foreach (var key in keySorted)
        {
            if (remainingAmount <= 0) break;
            
            decimal allocatedAmount = 0;
            
            if (balances[key.Key] >= remainingAmount)
            {
                allocatedAmount = remainingAmount;
            }

            else
            {
                allocatedAmount = balances[key.Key];
                
            }

            if (allocatedAmount == 0) continue;

            balances[key.Key] -= allocatedAmount;
            remainingAmount -= allocatedAmount;
            allocations.Add(new PaymentAllocation(
                    key.Key,
                    transaction.Id,
                    allocatedAmount));
        }
        return remainingAmount;
        
    }
}
