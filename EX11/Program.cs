namespace Dz10.Chapter11;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.WriteLine("Укажите 11.1, 11.2, hm11.1 или hm11.2.");
            return;
        }

        switch (args[0])
        {
            case "11.1":
            case "11.2":
                Console.WriteLine($"Упражнение {args[0]}.");
                Dz10.BankDemo.BankDemo.Run();
                break;
            case "hm11.1":
            case "hm11.2":
                Console.WriteLine($"Домашнее задание {args[0].Substring(2)}.");
                Dz10.BuildingDemo.BuildingDemo.Run();
                break;
            default:
                Console.WriteLine("Неизвестный номер задания.");
                break;
        }
    }
}
