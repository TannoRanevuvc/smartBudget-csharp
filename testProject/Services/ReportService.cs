using SmartBudget.Enums;
using SmartBudget.Models;
using SmartBudget.Repositories;

namespace SmartBudget.Services
{
    public class ReportService
    {
        private readonly AccountRepository _accountRepo;
        private readonly TransactionRepository _txRepo;

        public ReportService(AccountRepository accountRepo, TransactionRepository txRepo)
        {
            _accountRepo = accountRepo;
            _txRepo = txRepo;
        }

        // Общий баланс по всем счетам
        public decimal GetTotalBalance()
        {
            return _accountRepo
                .GetAll()
                .Sum(a => a.Balance);
        }

        // Сумма расходов за период
        public decimal GetTotalExpenses(DateTime from, DateTime to)
        {
            return _txRepo
                .GetAll()
                .Where(t => t.Type == TransactionType.Expense)
                .Where(t => t.CreatedAt >= from && t.CreatedAt <= to)
                .Sum(t => t.Amount);
        }

        // Сумма доходов за период
        public decimal GetTotalIncome(DateTime from, DateTime to)
        {
            return _txRepo
                .GetAll()
                .Where(t => t.Type == TransactionType.Income)
                .Where(t => t.CreatedAt >= from && t.CreatedAt <= to)
                .Sum(t => t.Amount);
        }

        // Расходы сгруппированные по категориям
        public Dictionary<Category, decimal> GetExpensesByCategory()
        {
            return _txRepo
                .GetAll()
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(t => t.Amount)
                );
        }

        // Топ N самых крупных расходов
        public IEnumerable<Transaction> GetTopExpenses(int count)
        {
            return _txRepo
                .GetAll()
                .Where(t => t.Type == TransactionType.Expense)
                .OrderByDescending(t => t.Amount)
                .Take(count);
        }

        // Транзакции за сегодня
        public IEnumerable<Transaction> GetTodayTransactions()
        {
            return _txRepo
                .GetAll()
                .Where(t => t.CreatedAt.Date == DateTime.Today)
                .OrderBy(t => t.CreatedAt);
        }
    }
}