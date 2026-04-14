namespace Library
{
    interface IRepository<T>
    {
        void Add(T item);
        void Remove(uint id);
        List<T> GetAll();
        T GetById(uint id);

        List<T> SortByYear();
        List<T> SortByName();
        List<Book> FindByAuthor(string author);
    }
}