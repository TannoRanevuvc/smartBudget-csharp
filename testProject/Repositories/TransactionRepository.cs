using SmartBudget.Enums;
using SmartBudget.Models;

namespace SmartBudget.Repositories
{
    public class TransactionRepository : GenericRepository<Transaction>
    {
        protected override Guid GetId(Transaction item) => item.Id;

        public IEnumerable<Transaction> GetByAccountId(Guid accountId)
        {
            return _items.Where(t => t.AccountId == accountId);
        }

        public IEnumerable<Transaction> GetByCategory(Category category)
        {
            return _items.Where(t => t.Category == category);
        }

        public IEnumerable<Transaction> GetByPeriod(DateTime from, DateTime to)
        {
            return _items.Where(t => t.CreatedAt >= from && t.CreatedAt <= to);
        }
    }
}