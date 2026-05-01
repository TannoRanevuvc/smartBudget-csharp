namespace SmartBudget.Repositories
{
    public interface IRepository<T>
    {
        void Add(T item);
        T? GetById(Guid id);
        IEnumerable<T> GetAll();
        void Remove(Guid id);
    }
}