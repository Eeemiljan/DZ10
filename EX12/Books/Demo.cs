namespace Dz10.Books;

class Demo
{
    static int ByTitle(Book a, Book b)
    {
        return string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase);
    }

    static int ByAuthor(Book a, Book b)
    {
        return string.Compare(a.Author, b.Author, StringComparison.OrdinalIgnoreCase);
    }

    static int ByPublisher(Book a, Book b)
    {
        return string.Compare(a.Publisher, b.Publisher, StringComparison.OrdinalIgnoreCase);
    }

    internal static void Run()
    {
        Console.WriteLine("Домашнее задание 12.2. Сортировка книг делегатом. Ввод не требуется.");

        Book[] books =
        {
            new Book("Тихий берег", "Анна Белова", "Лист"),
            new Book("Город и ветер", "Михаил Орлов", "Маяк"),
            new Book("Дорога к морю", "Вера Соколова", "Азбука")
        };

        BookCollection collection = new BookCollection(books);

        Console.WriteLine("\nПо названию:");
        collection.Sort(ByTitle);
        collection.Print();

        Console.WriteLine("\nПо автору:");
        collection.Sort(ByAuthor);
        collection.Print();

        Console.WriteLine("\nПо издательству:");
        collection.Sort(ByPublisher);
        collection.Print();
    }
}
