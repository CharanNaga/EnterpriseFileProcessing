namespace EFPRP.Collections
{
    public class BatchResult<T>
    {
        private readonly List<T> items = new();
        public int Count => items.Count;
        public void Add(T item) => items.Add(item);
        public IReadOnlyList<T> GetItems() => items;
        public void Clear() => items.Clear();
    }
}