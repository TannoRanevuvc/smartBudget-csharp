using SmartBudget.Enums;

namespace SmartBudget.Models
{
    public class DebitAccount : Account
    {
        public DebitAccount(string name, decimal initialBalance = 0)
            : base(name, AccountType.Card, initialBalance)
        {
        }

        public override string GetInfo()
        {
            return $"Дебит | {Name} | Баланс>: {Balance:F2} RUB";
        }
    }
}