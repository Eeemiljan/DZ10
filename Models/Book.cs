namespace Dz10.Books;

class Book
{
    public readonly string Title;
    public readonly string Author;
    public readonly string Publisher;

    public Book(string title, string author, string publisher)
    {
        Title = title;
        Author = author;
        Publisher = publisher;
    }
}
