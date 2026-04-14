using System.Linq;

namespace Library
{
    class Repository<T> : IRepository<T> where T : LibraryItem
    {
        private List<T> items = new List<T>();

        public void Add(T item) => items.Add(item);

        public void Remove(uint id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item != null)
                items.Remove(item);
            else
                Console.WriteLine("Item not found");
        }

        public List<T> GetAll() => items;

        public T GetById(uint id) =>
            items.FirstOrDefault(x => x.Id == id);

        public List<T> SortByYear()
        {
            return items
                .OrderBy(x => x.Year)
                .ToList();
        }

        public List<T> SortByName()
        {
            return items
                .OrderBy(x => x.Name)
                .ToList();
        }

        public List<Book> FindByAuthor(string author)
        {
            return items
                .OfType<Book>()
                .Where(b => b.Author.ToLower().Contains(author.ToLower()))
                .ToList();
        }
    }
}