namespace SmartBudget.Exceptions
{
    public class InsufficientFundsException : BudgetException
    {
        public decimal CurrentBalance { get; }
        public decimal RequestedAmount { get; }

        public InsufficientFundsException(decimal currentBalance, decimal requestedAmount)
            : base($"Недостаточно средств. Баланс: {currentBalance:F2}, Запрошено: {requestedAmount:F2}")
        {
            CurrentBalance = currentBalance;
            RequestedAmount = requestedAmount;
        }
    }
}