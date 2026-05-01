using SmartBudget.Enums;
using SmartBudget.Models;
using SmartBudget.Repositories;
using SmartBudget.Services;
using SmartBudget.Utils;

Console.WriteLine("SmartBudget started");

var accountRepo = new AccountRepository();
var txRepo = new TransactionRepository();
var budgetService = new BudgetService(accountRepo, txRepo);
var reportService = new ReportService(accountRepo, txRepo);
var storage = new DataStorage();
var bankClient = new AsyncBankClient();
var syncService = new SyncService(accountRepo, bankClient);

// Создаём счета
var card = budgetService.CreateAccount("Основная карта", AccountType.Card, 5000m);
var savings = budgetService.CreateAccount("Копилка", AccountType.Savings, 10000m);

// Операции
budgetService.MakeIncome(card.Id, 50000m, Category.Salary, "Зарплата");
budgetService.MakeExpense(card.Id, 200m, Category.Food, "Обед");
budgetService.MakeExpense(card.Id, 1500m, Category.Entertainment, "Кино");
budgetService.MakeExpense(card.Id, 500m, Category.Transport, "Такси");

// Generics 
Console.WriteLine("--- Generic методы ---");
Console.WriteLine($"Всего счетов: {accountRepo.Count}");
Console.WriteLine($"Всего транзакций: {txRepo.Count}");
Console.WriteLine($"Карта существует: {accountRepo.Exists(card.Id)}");
Console.WriteLine($"Случайный ID существует: {accountRepo.Exists(Guid.NewGuid())}");

// Отчёты
Console.WriteLine("\n--- Отчёт ---");
Console.WriteLine($"Общий баланс: {reportService.GetTotalBalance():F2} RUB");

var byCategory = reportService.GetExpensesByCategory();
Console.WriteLine("\nРасходы по категориям:");
foreach (var (category, amount) in byCategory.OrderByDescending(x => x.Value))
    Console.WriteLine($"  {category,-15} {amount:F2} RUB");

// Сохраняем
Console.WriteLine("\n--- Сохранение ---");
storage.SaveAccounts(accountRepo.GetAll());
storage.SaveTransactions(txRepo.GetAll());

// Async синхронизация
Console.WriteLine("\n--- Синхронизация ---");
await syncService.SyncAccountAsync(card.Id, "4111-1111-1111-1111");

Console.WriteLine("\nГотово!");