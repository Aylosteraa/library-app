namespace Library
{
    class Book : LibraryItem
    {

        public string Author {get; set;}

        public Book (string name, int year, string author): base(name, year)
        {
            Author = author;
        }
        public override string ShowInfo()
        {
            return ("|{Id}|{Name}|{Year}|{Author}|");
        }
    }
}