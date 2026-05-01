using SmartBudget.Enums;
using System.Data;
using SmartBudget.Exceptions;

namespace SmartBudget.Models
{
    public abstract class Account
    {
        // Свойства класса
        public Guid Id { get; set;  }
        public string Name { get; set; }
        public AccountType Type { get; }
        public decimal Balance { get; protected set; }
        public DateTime CreatedAt { get; set; }

        public Account(string name, AccountType type, decimal initialBalance = 0)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException("Имя", "Имя не может быть пустым или состоять из пробелов");
            if (initialBalance < 0)
                throw new ValidationException("Начальный баланс", "Начальный баланс не может быть отрицательным");

            Id = Guid.NewGuid();
            Name = name;
            Type = type;
            Balance = initialBalance;
            CreatedAt = DateTime.Now;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма пополнения не может быть отрицательной");

            Balance += amount;
        }

        public virtual void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ValidationException("Сумма", "Сумма снятия не может быть отрицательной");

            if (amount > Balance)
                throw new InsufficientFundsException(Balance, amount);

            Balance -= amount;
        }

        public override string ToString()
        {
            return $"[{Type}] {Name} — {Balance:F2} RUB";
        }

        public abstract string GetInfo();
    }
}