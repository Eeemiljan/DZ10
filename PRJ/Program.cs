namespace Dz10.Tasks;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Проект DZ10. Мероприятия и хобби.");
        Console.WriteLine("1 — Розыгрыш участников мероприятия.");
        Console.WriteLine("2 — Реакции людей на событие.");
        Console.Write("Выберите задачу (1 или 2): ");

        string? choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    EventLottery lottery = new EventLottery();
                    lottery.Run();
                    break;
                case "2":
                    RunHobbies();
                    break;
                default:
                    Console.WriteLine("Нужно выбрать 1 или 2.");
                    break;
            }
        }
        catch (IOException error)
        {
            Console.WriteLine($"Ошибка работы с файлом: {error.Message}");
        }
        catch (FormatException error)
        {
            Console.WriteLine(error.Message);
        }
    }

    private static void RunHobbies()
    {
        Console.WriteLine("Задача 2. События по интересам. Введите номер события.");

        string[] events =
        {
            "Выход сериала", "Концерт", "Шахматный турнир"
        };

        IHobbyListener[] listeners =
        {
            new Person("Анна", events[0], "Посмотрю первую серию вечером!"),
            new Person("Михаил", events[1], "Пора брать билет!"),
            new Person("Вера", events[2], "Я запишусь на турнир!")
        };

        HobbyEvents publisher = new HobbyEvents();

        foreach (IHobbyListener listener in listeners)
        {
            publisher.EventPublished += listener.React;
        }

        for (int i = 0; i < events.Length; i++)
        {
            Console.WriteLine($"{i + 1} — {events[i]}");
        }

        if (!int.TryParse(Console.ReadLine(), out int number)
            || number < 1 || number > events.Length)
        {
            Console.WriteLine("Нет события с таким номером.");
            return;
        }

        publisher.Publish(events[number - 1]);
    }
}
