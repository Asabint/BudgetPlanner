using BudgetPlanner.Scripts.Enums;
using BudgetPlanner.Scripts.Models;
using BudgetPlanner.Scripts.Services;

namespace BudgetPlanner.Tests;

public class TransactionGeneratorTests
{
    [Fact]
    public void Generate_OnceIncome_ReturnSingleTransaction()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = new();

        incomes.Add(
            new Income(
                1000,
                FinancialFrequency.Once,
                new DateOnly(2026, 12, 31),
                bank1));

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2027, 12, 1)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Single(result);
        Assert.Equal(new DateOnly(2026, 12, 31), result.First().Date);
        Assert.Equal(1000, result.First().Amount);
        Assert.Equal(TransactionType.Income, result.First().Type);
        Assert.Same(bank1, result.First().Account);
    }

    [Fact]
    public void Generate_OnceIncomeBeforePeriod_ReturnsEmptyList()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Once,
                new DateOnly(2026, 11, 30),
                bank1)
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2027, 12, 1)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Empty(result);
    }

    [Fact]
    public void Generate_OnceIncomeAfterPeriod_ReturnsEmptyList()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Once,
                new DateOnly(2027, 12, 2),
                bank1)
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2027, 12, 1)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Empty(result);
    }

    [Fact]
    public void Generate_TwoIncomesAtBordersOfPeriod_ReturnsTwoTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Once,
                new DateOnly(2026, 12, 1),
                bank1),
                new Income(
                2000,
                FinancialFrequency.Once,
                new DateOnly(2027, 12, 1),
                bank1),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2027, 12, 1)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(2, result.Count);

        Assert.Equal(new DateOnly(2026, 12, 1), result[0].Date);
        Assert.Equal(1000, result[0].Amount);

        Assert.Equal(new DateOnly(2027, 12, 1), result[1].Date);
        Assert.Equal(2000, result[1].Amount);
    }

    [Fact]
    public void Generate_WeeklyIncome_ReturnsFourTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Weekly,
                new DateOnly(2026, 12, 1),
                bank1,
                endDate: new DateOnly(2026, 12, 22)
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2027, 12, 1)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(4, result.Count);

        Assert.All(result, t => Assert.Equal(1000, t.Amount));

        Assert.Equal(new DateOnly(2026, 12, 1), result[0].Date);
        Assert.Equal(new DateOnly(2026, 12, 8), result[1].Date);
        Assert.Equal(new DateOnly(2026, 12, 15), result[2].Date);
        Assert.Equal(new DateOnly(2026, 12, 22), result[3].Date);
    }

    [Fact]
    public void Generate_WeeklyIncomeStartBeforePeriod_ReturnsThreeTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Weekly,
                new DateOnly(2026, 12, 1),
                bank1,
                endDate: new DateOnly(2026, 12, 22)
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 8),
            new DateOnly(2027, 12, 1)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(3, result.Count);

        Assert.All(result, t => Assert.Equal(1000, t.Amount));

        Assert.Equal(new DateOnly(2026, 12, 8), result[0].Date);
        Assert.Equal(new DateOnly(2026, 12, 15), result[1].Date);
        Assert.Equal(new DateOnly(2026, 12, 22), result[2].Date);
    }

    [Fact]
    public void Generate_WeeklyIncomeStartAfterPeriod_ReturnsEmptyList()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Weekly,
                new DateOnly(2027, 12, 1),
                bank1
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 8),
            new DateOnly(2027, 11, 30)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Empty(result);
    }

    [Fact]
    public void Generate_BiWeeklyIncome_ReturnsFourTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.BiWeekly,
                new DateOnly(2026, 12, 1),
                bank1
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2027, 1, 12)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.All(result, t => Assert.Equal(1000, t.Amount));
        Assert.Equal(4, result.Count);
        Assert.Equal(new DateOnly(2026, 12, 1), result[0].Date);
        Assert.Equal(new DateOnly(2026, 12, 15), result[1].Date);
        Assert.Equal(new DateOnly(2026, 12, 29), result[2].Date);
        Assert.Equal(new DateOnly(2027, 1, 12), result[3].Date);

    }

    [Fact]
    public void Generate_BiWeeklyIncomeStartBeforePeriod_ReturnsThreeTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.BiWeekly,
                new DateOnly(2026, 12, 1),
                bank1
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 8),
            new DateOnly(2027, 1, 12)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(3, result.Count);
        Assert.All(result, t => Assert.Equal(1000, t.Amount));
        Assert.Equal(new DateOnly(2026, 12, 15), result[0].Date);
        Assert.Equal(new DateOnly(2026, 12, 29), result[1].Date);
        Assert.Equal(new DateOnly(2027, 1, 12), result[2].Date);
    }

    [Fact]
    public void Generate_BiWeeklyIncomeStartAfterPeriod_ReturnsEmptyList()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.BiWeekly,
                new DateOnly(2027, 1, 12),
                bank1
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 8),
            new DateOnly(2027, 1, 11)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Empty(result);
    }

    [Fact]
    public void Generate_MonthlyIncome_ReturnsFourTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Monthly,
                new DateOnly(2026, 12, 15),
                bank1
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 15),
            new DateOnly(2027, 3, 15)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(4, result.Count);
        Assert.All(result, t => Assert.Equal(1000, t.Amount));
        Assert.Equal(new DateOnly(2026, 12, 15), result[0].Date);
        Assert.Equal(new DateOnly(2027, 1, 15), result[1].Date);
        Assert.Equal(new DateOnly(2027, 2, 15), result[2].Date);
        Assert.Equal(new DateOnly(2027, 3, 15), result[3].Date);
    }

    [Fact]
    public void Generate_MonthlyIncomeStartBefore_ReturnsThreeTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Monthly,
                new DateOnly(2026, 12, 15),
                bank1
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 31),
            new DateOnly(2027, 3, 15)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(3, result.Count);
        Assert.All(result, t => Assert.Equal(1000, t.Amount));
        Assert.Equal(new DateOnly(2027, 1, 15), result[0].Date);
        Assert.Equal(new DateOnly(2027, 2, 15), result[1].Date);
        Assert.Equal(new DateOnly(2027, 3, 15), result[2].Date);
    }

    [Fact]
    public void Generate_MonthlyIncomeStartAfter_ReturnsEmptyList()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Monthly,
                new DateOnly(2027, 3, 16),
                bank1
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 31),
            new DateOnly(2027, 3, 15)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Empty(result);
    }

    [Fact]
    public void Generate_MonthlyIncomeStartingOn31st_ReturnsSixTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Monthly,
                new DateOnly(2026, 12, 31),
                bank1
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 10, 15),
            new DateOnly(2027, 5, 31)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(6, result.Count);
        Assert.All(result, t => Assert.Equal(1000, t.Amount));
        Assert.Equal(new DateOnly(2026, 12, 31), result[0].Date);
        Assert.Equal(new DateOnly(2027, 1, 31), result[1].Date);
        Assert.Equal(new DateOnly(2027, 2, 28), result[2].Date);
        Assert.Equal(new DateOnly(2027, 3, 31), result[3].Date);
        Assert.Equal(new DateOnly(2027, 4, 30), result[4].Date);
        Assert.Equal(new DateOnly(2027, 5, 31), result[5].Date);
    }

    [Fact]
    public void Generate_MonthlyIncomeInLeapYear_ReturnsthreeTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
                1000,
                FinancialFrequency.Monthly,
                new DateOnly(2028, 1, 31),
                bank1
                ),
            ];

        List<Expense> expenses = new();

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2028, 1, 1),
            new DateOnly(2028, 4, 2)
            );

        TransactionGenerator generator = new();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(3, result.Count);
        Assert.All(result, t => Assert.Equal(1000, t.Amount));
        Assert.Equal(new DateOnly(2028, 1, 31), result[0].Date);
        Assert.Equal(new DateOnly(2028, 2, 29), result[1].Date);
        Assert.Equal(new DateOnly(2028, 3, 31), result[2].Date);
    }

    [Fact]
    public void Generate_WeeklyIncomeEndDate_ReturnsThreeTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
            1000,
            FinancialFrequency.Weekly,
            new DateOnly(2026, 12, 1),
            bank1,
            endDate: new DateOnly(2026, 12, 15))
        ];

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: new List<Expense>(),
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        TransactionGenerator generator = new TransactionGenerator();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(3, result.Count);
        Assert.Equal(
            new DateOnly(2026, 12, 1),
            result[0].Date);
        Assert.Equal(
            new DateOnly(2026, 12, 8),
            result[1].Date);
        Assert.Equal(
            new DateOnly(2026, 12, 15),
            result[2].Date);
    }

    [Fact]
    public void Generate_WeeklyIncomeEndBeforePeriod_ReturnsEmptyList()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
            1000,
            FinancialFrequency.Weekly,
            new DateOnly(2026, 12, 1),
            bank1,
            endDate: new DateOnly(2026, 12, 7))
        ];

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: new List<Expense>(),
            bank1,
            new DateOnly(2026, 12, 8),
            new DateOnly(2026, 12, 31));

        TransactionGenerator generator = new TransactionGenerator();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Empty(result);
    }

    [Fact]
    public void Generate_WeeklyIncomeEndOnPeriodStart_ReturnsOneTransaction()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
            1000,
            FinancialFrequency.Weekly,
            new DateOnly(2026, 12, 1),
            bank1,
            endDate: new DateOnly(2026, 12, 8))
        ];

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: new List<Expense>(),
            bank1,
            new DateOnly(2026, 12, 8),
            new DateOnly(2026, 12, 31));

        TransactionGenerator generator = new TransactionGenerator();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Single(result);
        Assert.Equal(new DateOnly(2026, 12, 8), result[0].Date);
    }

    [Fact]
    public void Generate_OnceExpense_ReturnsSingleTransaction()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Expense> expenses = [
            new Expense(
            1000,
            FinancialFrequency.Once,
            new DateOnly(2026, 12, 15))
        ];

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: new List<Income>(),
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        TransactionGenerator generator = new TransactionGenerator();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Single(result);
        Assert.Equal(new DateOnly(2026, 12, 15), result[0].Date);
        Assert.Equal(1000, result[0].Amount);
        Assert.Equal(TransactionType.Expense, result[0].Type);
        Assert.Equal(bank1, result[0].Account);
    }

    [Fact]
    public void Generate_WeeklyExpense_ReturnsFourTransactions()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Expense> expenses = [
            new Expense(
            1000,
            FinancialFrequency.Weekly,
            new DateOnly(2026, 12, 1),
            endDate: new DateOnly(2026, 12, 22))
        ];

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: new List<Income>(),
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 22));

        TransactionGenerator generator = new TransactionGenerator();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(4, result.Count);
        Assert.All(result, t => Assert.Equal(1000, t.Amount));

        Assert.All(result, t =>
            Assert.Equal(TransactionType.Expense, t.Type));

        Assert.Equal(new DateOnly(2026, 12, 1), result[0].Date);
        Assert.Equal(new DateOnly(2026, 12, 8), result[1].Date);
        Assert.Equal(new DateOnly(2026, 12, 15), result[2].Date);
        Assert.Equal(new DateOnly(2026, 12, 22), result[3].Date);
    }

    [Fact]
    public void Generate_ExpenseWithoutAccount_UsesDefaultAccount()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        FinancialAccount bank2 = funds.AddAccount(
            accountName: "Bank2",
            type: FinancialAccountType.Bank,
            5000);

        List<Expense> expenses = [
            new Expense(
            1000,
            FinancialFrequency.Once,
            new DateOnly(2026, 12, 15))
        ];

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: new List<Income>(),
            expenses: expenses,
            bank2,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        TransactionGenerator generator = new TransactionGenerator();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Single(result);
        Assert.Equal(bank2, result[0].Account);
    }

    [Fact]
    public void Generate_ExpenseWithAccount_UsesExpenseAccount()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        FinancialAccount bank2 = funds.AddAccount(
            accountName: "Bank2",
            type: FinancialAccountType.Bank,
            5000);

        List<Expense> expenses = [
            new Expense(
            1000,
            FinancialFrequency.Once,
            new DateOnly(2026, 12, 15),
            account: bank1)
        ];

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: new List<Income>(),
            expenses: expenses,
            bank2,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        TransactionGenerator generator = new TransactionGenerator();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Single(result);
        Assert.Equal(bank1, result[0].Account);
    }

    [Fact]
    public void Generate_TransactionsOnDifferentDates_ReturnsSortedByDate()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        List<Income> incomes = [
            new Income(
            1000,
            FinancialFrequency.Once,
            new DateOnly(2026, 12, 20),
            bank1)
        ];

        List<Expense> expenses = [
            new Expense(
            500,
            FinancialFrequency.Once,
            new DateOnly(2026, 12, 10))
        ];

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        TransactionGenerator generator = new TransactionGenerator();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(2, result.Count);
        Assert.Equal(new DateOnly(2026, 12, 10), result[0].Date);
        Assert.Equal(new DateOnly(2026, 12, 20), result[1].Date);
    }

    [Fact]
    public void Generate_IncomeAndExpenseOnSameDate_ReturnsExpenseFirst()
    {
        Funds funds = new Funds();

        FinancialAccount bank1 = funds.AddAccount(
            accountName: "Bank1",
            type: FinancialAccountType.Bank,
            10000);

        DateOnly transactionDate = new DateOnly(2026, 12, 15);

        List<Income> incomes = [
            new Income(
            1000,
            FinancialFrequency.Once,
            transactionDate,
            bank1)
        ];

        List<Expense> expenses = [
            new Expense(
            500,
            FinancialFrequency.Once,
            transactionDate)
        ];

        BudgetScenario scenario = new BudgetScenario(
            funds: funds,
            incomes: incomes,
            expenses: expenses,
            bank1,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        TransactionGenerator generator = new TransactionGenerator();

        List<Transaction> result = generator.Generate(scenario);

        Assert.Equal(2, result.Count);
        Assert.Equal(transactionDate, result[0].Date);
        Assert.Equal(TransactionType.Expense, result[0].Type);
        Assert.Equal(transactionDate, result[1].Date);
        Assert.Equal(TransactionType.Income, result[1].Type);
    }


}
