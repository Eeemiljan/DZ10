namespace Dz10.Books;

delegate int CompareBooks(Book first, Book second);

class BookCollection
{
    private Book[] books;

    public BookCollection(Book[] books)
    {
        this.books = books;
    }

    public void Sort(CompareBooks compare)
    {
        for (int i = 1; i < books.Length; i++)
        {
            Book current = books[i];
            int j = i - 1;

            while (j >= 0 && compare(books[j], current) > 0)
            {
                books[j + 1] = books[j];
                j--;
            }

            books[j + 1] = current;
        }
    }

    public void Print()
    {
        foreach (Book book in books)
        {
            Console.WriteLine($"{book.Title} | {book.Author} | {book.Publisher}");
        }
    }
}
