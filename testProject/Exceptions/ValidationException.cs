namespace SmartBudget.Exceptions
{
    public class ValidationException : BudgetException
    {
        public string FieldName { get; }

        public ValidationException(string fieldName, string message)
            : base($"Ошибка валидации в '{fieldName}': {message}")
        {
            FieldName = fieldName;
        }
    }
}