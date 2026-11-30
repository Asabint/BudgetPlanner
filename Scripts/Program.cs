using BudgetPlanner.Scripts.Enums;
using BudgetPlanner.Scripts.Models;
using BudgetPlanner.Scripts.Services;

Funds funds = new Funds();

var acc1 = funds.AddAccount("Wallet", FinancialAccountType.Cash, 10000);
var acc2 = funds.AddAccount("Bank1", FinancialAccountType.Bank, 100000);
var acc3 = funds.AddAccount("Bank2", FinancialAccountType.Bank, 0);

Income salary = new Income(100000, FinancialFrequency.Monthly, new DateOnly(2027, 1, 1), acc3, null, "Salary");
Income freelance = new Income(5000, FinancialFrequency.Weekly, new DateOnly(2027, 1, 5), acc2, new DateOnly(2027, 2, 25), "Gamedev");
Expense renta = new Expense(30000, FinancialFrequency.Monthly, new DateOnly(2027, 1, 10), null, true);
Expense internet = new Expense(1000, FinancialFrequency.Once, new DateOnly(2027, 1, 19));
Expense internet2 = new Expense(1000, FinancialFrequency.Monthly, new DateOnly(2027, 1, 31));
Expense food = new Expense(8000, FinancialFrequency.BiWeekly, new DateOnly(2027, 1, 12), null, true, "food", acc1);

BudgetScenario scenario = new BudgetScenario(
    funds,
    new List<Income>() { salary, freelance },
    new List<Expense>() { renta, internet, food, internet2 },
    acc2,
    new DateOnly(2027, 6, 12),
    new DateOnly(2027, 12, 31));

TransactionGenerator actor = new TransactionGenerator();

var transactions = actor.Generate(scenario);

foreach (var transaction in transactions)
{
    Console.WriteLine(
        $"{transaction.Date} | " +
        $"{transaction.Type} | " +
        $"{transaction.Name} | " +
        $"{transaction.Amount} | " +
        $"{transaction.Account.Name}");
}