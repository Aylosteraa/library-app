using System;

namespace Library
{
  class Program
  {
    static void Main(string[] args)
    {
        List<LibraryItem> archive = new List<LibraryItem>();

        LibraryItem book = new Book("Sherlock", 1817, "Arthur");
        LibraryItem magazine = new Magazine("Forbs", 2025, "Forbs");

        archive.Add(book);
        archive.Add(magazine);

        foreach (LibraryItem item in archive)
            {
               Console.WriteLine(item.ShowInfo()); 
            }    

    }
  }
}