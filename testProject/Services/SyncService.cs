using SmartBudget.Exceptions;
using SmartBudget.Repositories;
using SmartBudget.Utils;

namespace SmartBudget.Services
{
    public class SyncService
    {
        private readonly AccountRepository _accountRepo;
        private readonly AsyncBankClient _bankClient;

        public SyncService(AccountRepository accountRepo, AsyncBankClient bankClient)
        {
            _accountRepo = accountRepo;
            _bankClient = bankClient;
        }

        public async Task SyncAccountAsync(Guid accountId, string cardNumber)
        {
            var account = _accountRepo.GetById(accountId)
                ?? throw new AccountNotFoundException(accountId);

            try
            {
                Console.WriteLine($"\nСинхронизируем счёт: {account.Name}");

                var bankBalance = await _bankClient.GetBalanceAsync(cardNumber);
                var history = await _bankClient.GetTransactionHistoryAsync(cardNumber);

                Console.WriteLine($"Баланс в банке: {bankBalance:F2} RUB");
                Console.WriteLine("История транзакций:");
                foreach (var tx in history)
                    Console.WriteLine($"  {tx}");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Ошибка синхронизации: {ex.Message}");
            }
        }

        public async Task SyncAllAccountsAsync(List<string> cardNumbers)
        {
            Console.WriteLine("\n=== Синхронизация всех счетов ===");

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                var balances = await _bankClient.GetBalancesAsync(cardNumbers);

                stopwatch.Stop();
                Console.WriteLine($"\nВсе счета синхронизированы за {stopwatch.ElapsedMilliseconds}мс");

                foreach (var (card, balance) in balances)
                    Console.WriteLine($"  {card}: {balance:F2} RUB");
            }
            catch (HttpRequestException ex)
            {
                stopwatch.Stop();
                Console.WriteLine($"Ошибка синхронизации: {ex.Message}");
                Console.WriteLine($"Время до ошибки: {stopwatch.ElapsedMilliseconds}мс");
            }
        }
    }
}