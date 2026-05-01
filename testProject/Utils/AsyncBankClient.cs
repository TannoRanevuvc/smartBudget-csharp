using SmartBudget.Models;

namespace SmartBudget.Utils
{
    public class AsyncBankClient
    {
        private readonly Random _random = new();

        // Симулируем получение баланса с сервера банка
        public async Task<decimal> GetBalanceAsync(string cardNumber)
        {
            Console.WriteLine($"[Bank API] Запрашиваем баланс карты {cardNumber}...");

            await Task.Delay(1500); // симулируем задержку сети

            var balance = _random.Next(1000, 100000);
            Console.WriteLine($"[Bank API] Баланс получен: {balance} RUB");
            return balance;
        }

        // Симулируем получение списка транзакций с сервера
        public async Task<List<string>> GetTransactionHistoryAsync(string cardNumber)
        {
            Console.WriteLine($"[Bank API] Загружаем историю карты {cardNumber}...");

            await Task.Delay(2000); // симулируем задержку

            return new List<string>
            {
                "15.04.2025 | -500 RUB | Супермаркет",
                "15.04.2025 | -200 RUB | Кофе",
                "14.04.2025 | +50000 RUB | Зарплата"
            };
        }

        // Запрашиваем несколько карт ОДНОВРЕМЕННО
        public async Task<Dictionary<string, decimal>> GetBalancesAsync(List<string> cardNumbers)
        {
            Console.WriteLine($"[Bank API] Запрашиваем {cardNumbers.Count} карт одновременно...");

            // Запускаем все запросы параллельно — не ждём каждый по очереди
            var tasks = cardNumbers.Select(card => GetBalanceAsync(card));
            var balances = await Task.WhenAll(tasks);

            return cardNumbers
                .Zip(balances, (card, balance) => new { card, balance })
                .ToDictionary(x => x.card, x => x.balance);
        }
    }
}