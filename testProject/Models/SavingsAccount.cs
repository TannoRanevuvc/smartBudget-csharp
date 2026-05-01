using SmartBudget.Enums;

namespace SmartBudget.Models
{
    public class SavingsAccount : Account
    {
        public decimal InterestRate { get; }

        public SavingsAccount(string name, decimal interestRate, decimal initialBalance = 0)
            : base(name, AccountType.Savings, initialBalance)
        {
            if (interestRate <= 0)
                throw new ArgumentException("Процентная ставка не может быть отрицательной");

            InterestRate = interestRate;
        }

        public void ApplyInterest()
        {
            var interest = Balance * InterestRate / 100;
            Balance += interest;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount > Balance * 0.9m)
                throw new InvalidOperationException("Нельзя снять более 90% средств с накопительного счёта");

            base.Withdraw(amount);
        }

        public override string GetInfo()
        {
            return $"Накопления | {Name} | Баланс: {Balance:F2} RUB | Ставка: {InterestRate}%";
        }
    }
}