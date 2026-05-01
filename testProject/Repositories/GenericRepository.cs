namespace SmartBudget.Repositories
{
    public abstract class GenericRepository<T> : IRepository<T>
        where T : class
    {
        protected readonly List<T> _items = new();
        protected abstract Guid GetId(T item);

        public virtual void Add(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            _items.Add(item);
        }

        public virtual T? GetById(Guid id)
        {
            return _items.FirstOrDefault(item => GetId(item) == id);
        }

        public virtual IEnumerable<T> GetAll()
        {
            return _items.AsReadOnly();
        }

        public virtual void Remove(Guid id)
        {
            var item = GetById(id);
            if (item == null)
                throw new InvalidOperationException($"Item with id {id} not found");

            _items.Remove(item);
        }

        public int Count => _items.Count;

        public bool Exists(Guid id) => GetById(id) != null;
    }
}