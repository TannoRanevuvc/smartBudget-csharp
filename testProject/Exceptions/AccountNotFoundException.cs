namespace SmartBudget.Exceptions
{
    public class AccountNotFoundException : BudgetException
    {
        public AccountNotFoundException(string accountName)
            : base($"Аккаунт '{accountName}' не найден")
        {
        }

        public AccountNotFoundException(Guid accountId)
            : base($"Акккаунт с ID '{accountId}' не найден")
        {
        }
    }
}