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

    [Fact]
    public void Calculate_Expenses_DecreaseBalances()
    {
        decimal startBalance1 = 1000m;
        decimal startBalance2 = 2000m;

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

        var expenses = new List<Expense>()
        {
            new Expense(1000, FinancialFrequency.Once, new DateOnly(2026,12,31)),
        };

        var scenario = new BudgetScenario(
            funds,
            new(),
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(startBalance1 - 1000, result.FinalBalances[acc1.Id]);
        Assert.Equal(startBalance2, result.FinalBalances[acc2.Id]);
        Assert.Empty(result.Deficits);
    }

    [Fact]
    public void Calculate_ExpensesAndAllocations_DecreaseBalances()
    {
        decimal startBalance1 = 1000m;
        decimal startBalance2 = 2000m;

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

        var expenses = new List<Expense>()
        {
            new Expense(1500, FinancialFrequency.Once, new DateOnly(2026,12,31)),
        };

        var scenario = new BudgetScenario(
            funds,
            new(),
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(startBalance1 - 1000, result.FinalBalances[acc1.Id]);
        Assert.Equal(startBalance2 - 500, result.FinalBalances[acc2.Id]);
        Assert.Equal(2, result.Allocations.Count);
        Assert.Empty(result.Deficits);
    }

    [Fact]
    public void Calculate_Expenses_PaymentForSpecifiedAccount()
    {
        decimal startBalance1 = 2000m;
        decimal startBalance2 = 3000m;
        decimal amount = 1500m;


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

        var expenses = new List<Expense>()
        {
            new Expense(amount, FinancialFrequency.Once, new DateOnly(2026,12,31), null, false, "", acc2),
        };

        var scenario = new BudgetScenario(
            funds,
            new(),
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(startBalance1, result.FinalBalances[acc1.Id]);
        Assert.Equal(startBalance2 - amount, result.FinalBalances[acc2.Id]);
        Assert.Empty(result.Deficits);
    }

    [Fact]
    public void Calculate_Expenses_PaymentWhenBalancesAreEqual()
    {
        decimal startBalance1 = 1000m;
        decimal startBalance2 = 1000m;
        decimal startBalance3 = 1000m;

        decimal spent = 1500m;


        var funds = new Funds();

        var acc1 = funds.AddAccount(
            "Bank1",
            FinancialAccountType.Bank,
            startBalance1);

        var acc2 = funds.AddAccount(
            "Bank2",
            FinancialAccountType.Bank,
            startBalance2);

        var acc3 = funds.AddAccount(
            "Bank3",
            FinancialAccountType.Bank,
            startBalance3);

        var startDate = new DateOnly(2026, 12, 12);
        var endDate = new DateOnly(2027, 12, 12);

        var expenses = new List<Expense>()
        {
            new Expense(
                amount: spent,
                frequency: FinancialFrequency.Once,
                startDate: new DateOnly(2026,12,31),
                account: acc1),
        };

        var scenario = new BudgetScenario(
            funds,
            new(),
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(startBalance1 - 1000, result.FinalBalances[acc1.Id]);
        Assert.Equal(startBalance2 - 500, result.FinalBalances[acc2.Id]);
        Assert.Equal(startBalance3, result.FinalBalances[acc3.Id]);
        Assert.Empty(result.Deficits);
        Assert.Equal(1000, result.Allocations.Single(a => a.AccountId == acc1.Id).Amount);
        Assert.Equal(500, result.Allocations.Single(a => a.AccountId == acc2.Id).Amount);
    }

    [Fact]
    public void Calculate_Expenses_ExistDeficits()
    {
        decimal startBalance1 = 1000m;
        decimal startBalance2 = 1000m;
        decimal startBalance3 = 1000m;

        decimal spent = 4500m;


        var funds = new Funds();

        var acc1 = funds.AddAccount(
            "Bank1",
            FinancialAccountType.Bank,
            startBalance1);

        var acc2 = funds.AddAccount(
            "Bank2",
            FinancialAccountType.Bank,
            startBalance2);

        var acc3 = funds.AddAccount(
            "Bank3",
            FinancialAccountType.Bank,
            startBalance3);

        var startDate = new DateOnly(2026, 12, 12);
        var endDate = new DateOnly(2027, 12, 12);

        var expenses = new List<Expense>()
        {
            new Expense(
                amount: spent,
                frequency: FinancialFrequency.Once,
                startDate: new DateOnly(2026,12,31),
                account: acc1),
        };

        var scenario = new BudgetScenario(
            funds,
            new(),
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(0, result.FinalBalances[acc1.Id]);
        Assert.Equal(0, result.FinalBalances[acc2.Id]);
        Assert.Equal(0, result.FinalBalances[acc3.Id]);
        Assert.Equal(1000, result.Allocations.Single(a => a.AccountId == acc1.Id).Amount);
        Assert.Equal(1000, result.Allocations.Single(a => a.AccountId == acc2.Id).Amount);
        Assert.Equal(1000, result.Allocations.Single(a => a.AccountId == acc3.Id).Amount);
        Assert.Equal(3, result.Allocations.Count);
        Assert.Equal(1500, result.Deficits.Sum(d => d.Amount));
        Assert.Single(result.Deficits);
        Assert.Equal(spent, result.Deficits.Sum(d => d.Amount) + result.Allocations.Sum(a => a.Amount));
    }

    [Fact]
    public void Calculate_Expenses_DoubleCalculation()
    {
        decimal startBalance1 = 1000m;
        decimal startBalance2 = 1000m;
        decimal startBalance3 = 1000m;

        decimal spent = 4500m;


        var funds = new Funds();

        var acc1 = funds.AddAccount(
            "Bank1",
            FinancialAccountType.Bank,
            startBalance1);

        var acc2 = funds.AddAccount(
            "Bank2",
            FinancialAccountType.Bank,
            startBalance2);

        var acc3 = funds.AddAccount(
            "Bank3",
            FinancialAccountType.Bank,
            startBalance3);

        var startDate = new DateOnly(2026, 12, 12);
        var endDate = new DateOnly(2027, 12, 12);

        var expenses = new List<Expense>()
    {
        new Expense(
            amount: spent,
            frequency: FinancialFrequency.Once,
            startDate: new DateOnly(2026,12,31),
            account: acc1),
    };

        var scenario = new BudgetScenario(
            funds,
            new(),
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);
        result = calculator.Calculate(scenario, transactions);


        Assert.Equal(0, result.FinalBalances[acc1.Id]);
        Assert.Equal(0, result.FinalBalances[acc2.Id]);
        Assert.Equal(0, result.FinalBalances[acc3.Id]);
        Assert.Equal(1000, result.Allocations.Single(a => a.AccountId == acc1.Id).Amount);
        Assert.Equal(1000, result.Allocations.Single(a => a.AccountId == acc2.Id).Amount);
        Assert.Equal(1000, result.Allocations.Single(a => a.AccountId == acc3.Id).Amount);
        Assert.Equal(3, result.Allocations.Count);
        Assert.Equal(1500, result.Deficits.Sum(d => d.Amount));
        Assert.Single(transactions);
    }

    [Fact]
    public void Calculate_Expenses_PreserveInitialBalances()
    {
        decimal startBalance1 = 1000m;
        decimal startBalance2 = 1000m;
        decimal startBalance3 = 1000m;

        decimal spent = 4500m;


        var funds = new Funds();

        var acc1 = funds.AddAccount(
            "Bank1",
            FinancialAccountType.Bank,
            startBalance1);

        var acc2 = funds.AddAccount(
            "Bank2",
            FinancialAccountType.Bank,
            startBalance2);

        var acc3 = funds.AddAccount(
            "Bank3",
            FinancialAccountType.Bank,
            startBalance3);

        var startDate = new DateOnly(2026, 12, 12);
        var endDate = new DateOnly(2027, 12, 12);

        var expenses = new List<Expense>()
    {
        new Expense(
            amount: spent,
            frequency: FinancialFrequency.Once,
            startDate: new DateOnly(2026,12,31),
            account: acc1),
    };

        var scenario = new BudgetScenario(
            funds,
            new(),
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(startBalance1, acc1.Balance);
        Assert.Equal(startBalance2, acc2.Balance);
        Assert.Equal(startBalance3, acc3.Balance);

        Assert.Equal(0, result.FinalBalances[acc1.Id]);
        Assert.Equal(0, result.FinalBalances[acc2.Id]);
        Assert.Equal(0, result.FinalBalances[acc3.Id]);
    }
}
