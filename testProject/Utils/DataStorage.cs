using System.Text.Json;
using SmartBudget.Models;
using SmartBudget.Repositories;

namespace SmartBudget.Utils
{
    public class DataStorage
    {
        private readonly string _accountsPath;
        private readonly string _transactionsPath;

        public DataStorage(string folderPath = "data")
        {
            Directory.CreateDirectory(folderPath);
            _accountsPath = Path.Combine(folderPath, "accounts.json");
            _transactionsPath = Path.Combine(folderPath, "transactions.json");
        }

        public void SaveAccounts(IEnumerable<Account> accounts)
        {
            var dtos = accounts.Select(AccountDto.FromAccount);
            var json = JsonSerializer.Serialize(dtos, JsonHelper.Options);
            File.WriteAllText(_accountsPath, json);
            Console.WriteLine($"Accounts saved to {_accountsPath}");
        }

        public void SaveTransactions(IEnumerable<Transaction> transactions)
        {
            var json = JsonSerializer.Serialize(transactions, JsonHelper.Options);
            File.WriteAllText(_transactionsPath, json);
            Console.WriteLine($"Transactions saved to {_transactionsPath}");
        }

        public List<AccountDto> LoadAccounts()
        {
            if (!File.Exists(_accountsPath))
                return new List<AccountDto>();

            var json = File.ReadAllText(_accountsPath);
            return JsonSerializer.Deserialize<List<AccountDto>>(json, JsonHelper.Options)
                ?? new List<AccountDto>();
        }

        public List<Transaction> LoadTransactions()
        {
            if (!File.Exists(_transactionsPath))
                return new List<Transaction>();

            var json = File.ReadAllText(_transactionsPath);
            return JsonSerializer.Deserialize<List<Transaction>>(json, JsonHelper.Options)
                ?? new List<Transaction>();
        }
    }
}