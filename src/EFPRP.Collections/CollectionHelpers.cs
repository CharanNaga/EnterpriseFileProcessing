namespace EFPRP.Collections
{
    public static class CollectionHelpers
    {
        public static void DisplayItems<T>(IEnumerable<T> items)
        {
            foreach (T item in items)
            {
                Console.WriteLine(item);
            }
        }

        public static bool ContainsItem<T>(IEnumerable<T> items, T searchItem)
        {
            return items.Contains(searchItem);
        }
    }
}
