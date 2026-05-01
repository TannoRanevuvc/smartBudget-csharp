using SmartBudget.Enums;
using SmartBudget.Exceptions;
using SmartBudget.Models;
using SmartBudget.Repositories;

namespace SmartBudget.Services
{
    public class BudgetService
    {
        private readonly AccountRepository _accountRepo;
        private readonly TransactionRepository _txRepo;

        public BudgetService(AccountRepository accountRepo, TransactionRepository txRepo)
        {
            _accountRepo = accountRepo;
            _txRepo = txRepo;
        }

        public Account CreateAccount(string name, AccountType type, decimal initialBalance = 0)
        {
            Account account = type switch
            {
                AccountType.Card => new DebitAccount(name, initialBalance),
                AccountType.Savings => new SavingsAccount(name, 10m, initialBalance),
                AccountType.Cash => new DebitAccount(name, initialBalance),
                _ => throw new ValidationException("Тип", $"Неизвесный тип аккаунта: {type}")
            };

            _accountRepo.Add(account);
            return account;
        }

        public void MakeExpense(Guid accountId, decimal amount, Category category, string comment = "")
        {
            var account = _accountRepo.GetById(accountId)
                ?? throw new AccountNotFoundException(accountId);

            account.Withdraw(amount);

            _txRepo.Add(new Transaction(accountId, amount,
                TransactionType.Expense, category, comment));
        }

        public void MakeIncome(Guid accountId, decimal amount, Category category, string comment = "")
        {
            var account = _accountRepo.GetById(accountId)
                ?? throw new AccountNotFoundException(accountId);

            account.Deposit(amount);

            _txRepo.Add(new Transaction(accountId, amount,
                TransactionType.Income, category, comment));
        }
    }
}