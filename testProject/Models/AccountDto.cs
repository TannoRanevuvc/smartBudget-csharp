using SmartBudget.Enums;

namespace SmartBudget.Models
{
    public class AccountDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public AccountType Type { get; set; }
        public decimal Balance { get; set; }
        public decimal InterestRate { get; set; }
        public DateTime CreatedAt { get; set; }

        // Из Account в DTO — для сохранения
        public static AccountDto FromAccount(Account account)
        {
            return new AccountDto
            {
                Id = account.Id,
                Name = account.Name,
                Type = account.Type,
                Balance = account.Balance,
                CreatedAt = account.CreatedAt,
                InterestRate = account is SavingsAccount sa ? sa.InterestRate : 0m
            };
        }

        // Из DTO в Account — для загрузки
        public Account ToAccount()
        {
            Account account = Type switch
            {
                AccountType.Savings => new SavingsAccount(Name, InterestRate, Balance),
                _ => new DebitAccount(Name, Balance)
            };

            return account;
        }
    }
}