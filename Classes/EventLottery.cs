using System.Globalization;

namespace Dz10.Tasks;

class EventLottery
{
    private const string HistoryFile = "event-history.tsv";

    public void Run()
    {
        Console.WriteLine("Задача 1. Розыгрыш участников мероприятия.");
        Console.WriteLine("Введите название, дату и число участников от каждой группы.");

        string dataFile = Path.Combine(AppContext.BaseDirectory, "Data", "students.txt");
        Dictionary<string, List<Student>> groups = ReadStudents(dataFile);

        if (groups.Count < 2)
        {
            Console.WriteLine("Для розыгрыша нужны хотя бы две группы.");
            return;
        }

        Console.Write("Название: ");
        string name = (Console.ReadLine() ?? "").Trim();

        if (name == "" || name.Contains('\t'))
        {
            Console.WriteLine("Введите непустое название без табуляции.");
            return;
        }

        Console.Write("Дата мероприятия (дд.мм.гггг): ");
        if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime eventDate))
        {
            Console.WriteLine("Проверьте дату и её формат.");
            return;
        }

        Console.Write("Сколько участников нужно от каждой группы? ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count < 1)
        {
            Console.WriteLine("Введите положительное целое число.");
            return;
        }

        foreach (string group in groups.Keys)
        {
            if (groups[group].Count < count)
            {
                Console.WriteLine($"В группе {group} недостаточно студентов.");
                return;
            }
        }

        HashSet<string> recent = ReadRecentParticipants();
        Random random = new Random();
        List<Student> winners = new List<Student>();

        foreach (List<Student> students in groups.Values)
        {
            List<Student> candidates = new List<Student>(students);

            for (int i = 0; i < count; i++)
            {
                int index = PickCandidate(candidates, recent, random);
                winners.Add(candidates[index]);
                candidates.RemoveAt(index);
            }
        }

        SaveEvent(name, eventDate, winners);
    }

    private static Dictionary<string, List<Student>> ReadStudents(string path)
    {
        Dictionary<string, List<Student>> groups = new Dictionary<string, List<Student>>();
        HashSet<string> keys = new HashSet<string>();

        foreach (string line in File.ReadAllLines(path))
        {
            if (line.Trim() == "")
            {
                continue;
            }

            string[] parts = line.Split(';');

            if (parts.Length != 2 || parts[0].Trim() == "" || parts[1].Trim() == ""
                || line.Contains('\t'))
            {
                throw new FormatException("В students.txt ожидается строка «Имя;Группа».");
            }

            Student student = new Student(parts[0].Trim(), parts[1].Trim());

            if (!keys.Add(student.Key()))
            {
                throw new FormatException($"Студент продублирован: {student.Name} ({student.Group}).");
            }

            if (!groups.ContainsKey(student.Group))
            {
                groups.Add(student.Group, new List<Student>());
            }

            groups[student.Group].Add(student);
        }

        return groups;
    }

    private static HashSet<string> ReadRecentParticipants()
    {
        HashSet<string> recent = new HashSet<string>();

        if (!File.Exists(HistoryFile))
        {
            return recent;
        }

        string[] lines = File.ReadAllLines(HistoryFile);

        for (int i = Math.Max(0, lines.Length - 3); i < lines.Length; i++)
        {
            string[] fields = lines[i].Split('\t');

            for (int j = 3; j < fields.Length; j++)
            {
                recent.Add(fields[j]);
            }
        }

        return recent;
    }

    private static int PickCandidate(List<Student> candidates,
        HashSet<string> recent, Random random)
    {
        int[] weights = new int[candidates.Count];
        int total = 0;

        for (int i = 0; i < candidates.Count; i++)
        {
            int weight = 3;

            if (recent.Contains(candidates[i].Key()))
            {
                weight = 1;
            }

            weights[i] = weight;
            total = total + weight;
        }

        int ticket = random.Next(total);
        int index = 0;

        while (ticket >= weights[index])
        {
            ticket = ticket - weights[index];
            index++;
        }

        return index;
    }

    private static void SaveEvent(string name, DateTime eventDate, List<Student> winners)
    {
        string eventFolder = "EventData";
        Directory.CreateDirectory(eventFolder);

        int number = 1;
        string path = Path.Combine(eventFolder, $"event-{number}.txt");

        while (File.Exists(path))
        {
            number++;
            path = Path.Combine(eventFolder, $"event-{number}.txt");
        }

        File.WriteAllLines(path, new string[]
        {
            $"Мероприятие: {name}",
            $"Дата мероприятия: {eventDate:dd.MM.yyyy}",
            $"Дата розыгрыша: {DateTime.Today:dd.MM.yyyy}",
            "Участники:"
        });

        List<string> participants = new List<string>();
        List<string> record = new List<string>
        {
            DateTime.Today.ToString("yyyy-MM-dd"),
            name,
            eventDate.ToString("yyyy-MM-dd")
        };

        foreach (Student student in winners)
        {
            string person = $"{student.Name} — {student.Group}";
            participants.Add(person);
            record.Add(student.Key());
        }

        File.AppendAllLines(path, participants);
        File.AppendAllLines(HistoryFile, new string[] { string.Join("\t", record) });

        foreach (string person in participants)
        {
            Console.WriteLine(person);
        }

        Console.WriteLine($"Результат сохранён: {path}. История: {HistoryFile}.");
    }
}
