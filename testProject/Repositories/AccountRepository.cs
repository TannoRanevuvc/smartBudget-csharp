using SmartBudget.Enums;
using SmartBudget.Exceptions;
using SmartBudget.Models;

namespace SmartBudget.Repositories
{
    public class AccountRepository : GenericRepository<Account>
    {
        protected override Guid GetId(Account item) => item.Id;

        public override void Add(Account item)
        {
            if (_items.Any(a => a.Name == item.Name))
                throw new InvalidOperationException($"Account '{item.Name}' already exists");

            base.Add(item);
        }

        public Account? GetByName(string name)
        {
            return _items.FirstOrDefault(a => a.Name == name);
        }

        public IEnumerable<Account> GetByType(AccountType type)
        {
            return _items.Where(a => a.Type == type);
        }
    }
}