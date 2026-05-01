using SmartBudget.Enums;

namespace SmartBudget.Models
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public Category Category { get; set; }
        public string Comment { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        public Transaction(Guid accountId, decimal amount,
                           TransactionType type, Category category,
                           string comment = "")
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive");

            Id = Guid.NewGuid();
            AccountId = accountId;
            Amount = amount;
            Type = type;
            Category = category;
            Comment = comment;
            CreatedAt = DateTime.Now;
        }

        public override string ToString()
        {
            var sign = Type == TransactionType.Income ? "+" : "-";
            return $"{CreatedAt:dd.MM.yyyy} | {sign}{Amount:F2} RUB | {Category} | {Comment}";
        }
    }
}