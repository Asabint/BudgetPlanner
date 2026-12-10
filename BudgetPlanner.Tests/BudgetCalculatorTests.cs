using BudgetPlanner.Scripts.Enums;
using BudgetPlanner.Scripts.Models;
using BudgetPlanner.Scripts.Services;

namespace BudgetPlanner.Tests;

public class BudgetCalculatorTests
{
    [Fact]
    public void Calculate_NoTransactions_ReturnStartBalance()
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

    [Fact]
    public void Calculate_ExpenseAndIncomeOnSameDate_ExpenseProcessedFirst()
    {
        decimal startBalance1 = 10000m;

        decimal spent = 5000m;
        decimal income = 3000m;

        DateOnly date = new DateOnly(2026, 12, 15);

        var funds = new Funds();

        var acc1 = funds.AddAccount(
            "Bank1",
            FinancialAccountType.Bank,
            startBalance1);

        var startDate = new DateOnly(2026, 12, 12);
        var endDate = new DateOnly(2027, 12, 12);

        var expenses = new List<Expense>()
        {
            new Expense(
                amount: spent,
                frequency: FinancialFrequency.Once,
                date,
                account: acc1),
        };

        var incomes = new List<Income>()
        {
            new Income(
                amount: income,
                frequency: FinancialFrequency.Once,
                date,
                account: acc1),
        };

        var scenario = new BudgetScenario(
            funds,
            incomes,
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(TransactionType.Expense, transactions[0].Type);
        Assert.Equal(TransactionType.Income, transactions[1].Type);
        Assert.Equal(5000, result.Allocations[0].Amount);
        Assert.Equal(acc1.Id, result.Allocations[0].AccountId);
        Assert.Equal(8000, result.FinalBalances[acc1.Id]);
        Assert.Empty(result.Deficits);
        Assert.Equal(2, transactions.Count);
    }

    [Fact]
    public void Calculate_WeeklyIncomeAndExpense_ReturnCorrectBalance()
    {
        decimal startBalance1 = 0m;

        decimal income = 2000m;
        decimal spent = 500;

        DateOnly date1 = new DateOnly(2026, 12, 15);
        DateOnly date2 = new DateOnly(2026, 12, 16);

        var funds = new Funds();

        var acc1 = funds.AddAccount(
            "Bank1",
            FinancialAccountType.Bank,
            startBalance1);

        var startDate = new DateOnly(2026, 12, 1);
        var endDate = new DateOnly(2026, 12, 31);

        var expenses = new List<Expense>()
    {
        new Expense(
            amount: spent,
            frequency: FinancialFrequency.Weekly,
            date2,
            account: acc1),
    };

        var incomes = new List<Income>()
    {
        new Income(
            amount: income,
            frequency: FinancialFrequency.Weekly,
            date1,
            account: acc1),
    };

        var scenario = new BudgetScenario(
            funds,
            incomes,
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(4500, result.FinalBalances[acc1.Id]);
        Assert.Equal(6, transactions.Count);
        Assert.Equal(3, result.Allocations.Count);
        Assert.Empty(result.Deficits);
    }

    [Fact]
    public void Calculate_GenerateAndCalculateExpenses_PreserveIsMandatoryStatus()
    {
        decimal startBalance1 = 5000m;

        decimal spent1 = 1000;
        decimal spent2 = 2000;

        DateOnly date1 = new DateOnly(2026, 12, 15);
        DateOnly date2 = new DateOnly(2026, 12, 16);

        var funds = new Funds();

        var acc1 = funds.AddAccount(
            "Bank1",
            FinancialAccountType.Bank,
            startBalance1);

        var startDate = new DateOnly(2026, 12, 1);
        var endDate = new DateOnly(2026, 12, 31);

        var expenses = new List<Expense>()
    {
        new Expense(
            name: "mandatory",
            amount: spent1,
            frequency: FinancialFrequency.Once,
            startDate: date1,
            account: acc1,
            isMandatory: true
            ),
        new Expense(
            name: "not mandatory",
            amount: spent2,
            frequency: FinancialFrequency.Once,
            startDate: date2,
            account: acc1),
    };

        var incomes = new List<Income>()
    {
        
    };

        var scenario = new BudgetScenario(
            funds,
            incomes,
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(2000, result.FinalBalances[acc1.Id]);
        Assert.Equal(1, transactions.Count(t => t.IsMandatory == true));
        Assert.Equal(1, transactions.Count(t => t.IsMandatory == false));
        Assert.Equal(2, result.Allocations.Count);
        Assert.Empty(result.Deficits);
        Assert.True(transactions.Single(t => t.Name == expenses[0].Name).IsMandatory);
        Assert.False(transactions.Single(t => t.Name == expenses[1].Name).IsMandatory);
    }

    [Fact]
    public void Calculate_IncomeAfterExpense_PreservesPreviousDeficit()
    {
        decimal startBalance1 = 500m;

        decimal spent = 1500m;
        decimal income = 1000m;

        DateOnly date1 = new DateOnly(2026, 12, 15);
        DateOnly date2 = new DateOnly(2026, 12, 16);

        var funds = new Funds();

        var acc1 = funds.AddAccount(
            "Bank1",
            FinancialAccountType.Bank,
            startBalance1);

        var startDate = new DateOnly(2026, 12, 1);
        var endDate = new DateOnly(2026, 12, 31);

        var expenses = new List<Expense>()
    {
        new Expense(
            amount: spent,
            frequency: FinancialFrequency.Once,
            startDate: date1,
            account: acc1
            ),
    };

        var incomes = new List<Income>()
        {
            new Income(
            amount: income,
            frequency: FinancialFrequency.Once,
            startDate: date2,
            account: acc1),
        };

        var scenario = new BudgetScenario(
            funds,
            incomes,
            expenses,
            acc1,
            startDate,
            endDate);

        var calculator = new BudgetCalculator();

        var transactions = new TransactionGenerator().Generate(scenario);

        var result = calculator.Calculate(scenario, transactions);

        Assert.Equal(1000, result.FinalBalances[acc1.Id]);
        Assert.Single(result.Deficits);
        Assert.Equal(1000m, result.Deficits[0].Amount);
    }
}
