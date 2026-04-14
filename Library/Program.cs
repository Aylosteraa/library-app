using System;

namespace Library
{
    class Program
    {
        static void Main(string[] args)
        {
            IRepository<LibraryItem> archive = new Repository<LibraryItem>();

            archive.Add(new Book("Sherlock Holmes", 1892, "Arthur Conan Doyle"));
            archive.Add(new Book("Harry Potter", 1997, "J.K. Rowling"));
            archive.Add(new Magazine("Forbes", 2025, "Forbes"));
            archive.Add(new Magazine("Time", 2020, "Time"));

            Console.WriteLine("All items");
            ShowItems(archive.GetAll());

            Console.WriteLine("\nRemove item with Id = 2");
            archive.Remove(2);
            ShowItems(archive.GetAll());

            Console.WriteLine("\nSorted by year");
            ShowItems(archive.SortByYear());

            Console.WriteLine("\nSorted by name");
            ShowItems(archive.SortByName());

            Console.WriteLine("\nSearch by author: 'Rowling'");
            var foundBooks = archive.FindByAuthor("Rowling");
            ShowItems(foundBooks);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
        static void ShowItems(IEnumerable<LibraryItem> items)
        {
            foreach (var item in items)
            {
                Console.WriteLine(item.ShowInfo());
            }
        }
    }
}