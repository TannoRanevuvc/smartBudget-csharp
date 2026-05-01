using System;
using System.Collections.Generic;
using System.Text;

namespace SmartBudget.Models
{
    public struct Money
    {
        // Свойства структуры
        public decimal Amount {  get; }
        public string Currency { get; }

        public Money(decimal amount, string currency = "RUB")
        {
            if (amount < 0)
                throw new ArgumentException("Сумма не может быть отрицательной");

            Amount = amount;
            Currency = currency;
        }

        public override string ToString()
        {
            return $"{Amount:F2} {Currency}";
        }
    }
}
