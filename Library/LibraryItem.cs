namespace Library
{
    abstract class LibraryItem
    {
        private static uint counter = 1;
        public uint Id {get; private set;}
        public string Name {get; set;}
        public int Year {get; set;}

        public LibraryItem (string name, int year) {
            Id = counter++;
            Name = name;
            Year = year;
        }

        public abstract string ShowInfo();

    }
} 