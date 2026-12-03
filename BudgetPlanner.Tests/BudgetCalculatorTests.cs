using BudgetPlanner.Scripts.Enums;
using BudgetPlanner.Scripts.Models;
using BudgetPlanner.Scripts.Services;

namespace BudgetPlanner.Tests;

public class BudgetCalculatorTests
{
    [Fact]
    public void Calculate_NoTransactions_ReturnStartBalance ()
    {
        decimal startBalance1 = 100m;
        decimal startBalance2 = 200m;

        var funds = new Funds();
        var acc1 = funds.AddAccount(
            "Bank1",
            FinancialAccountType.Bank,
            startBalance1);
        var acc2 = funds.AddAccount(
            "Bank2",
            FinancialAccountType.Bank,
            startBalance2);

        var startDate = new DateOnly(2026, 12, 12);
        var endDate = new DateOnly(2027, 12, 12);

        var scenario = new BudgetScenario(
            funds,
            new(),
            new(),
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var result = calculator.Calculate(scenario, new());

        Assert.Equal(startBalance1, result.FinalBalances[acc1.Id]);
        Assert.Equal(startBalance2, result.FinalBalances[acc2.Id]);
    }

    [Fact]
    public void Calculate_Incomes_IncreaseBalances()
    {
        decimal startBalance1 = 100m;
        decimal startBalance2 = 200m;

        var funds = new Funds();
        var acc1 = funds.AddAccount(
            "Bank1",
            FinancialAccountType.Bank,
            startBalance1);
        var acc2 = funds.AddAccount(
            "Bank2",
            FinancialAccountType.Bank,
            startBalance2);

        var startDate = new DateOnly(2026, 12, 12);
        var endDate = new DateOnly(2027, 12, 12);

        var incomes = new List<Income>()
        {
            //new Income(100, FinancialFrequency.Weekly, startDate, acc1),
            new Income(999, FinancialFrequency.Once, new DateOnly(2026,12,31), acc1),
        };

        var scenario = new BudgetScenario(
            funds,
            incomes,
            new(),
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(startBalance1 + 999, result.FinalBalances[acc1.Id]);
        Assert.Equal(startBalance2, result.FinalBalances[acc2.Id]);
        Assert.Empty(result.Deficits);
    }
}
