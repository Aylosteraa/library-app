namespace Library
{
    class Magazine : LibraryItem
    {

        public string Publisher {get; set;}

        public Magazine (string name, int year, string publisher): base(name, year)
        {
            Publisher = publisher;
        }
        public override string ShowInfo()
        {
            return ("|{Id}|{Name}|{Year}|{Publisher}|");
        }
    }
}