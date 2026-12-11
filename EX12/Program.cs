namespace Dz10.Chapter12;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.WriteLine("Укажите 12.1, 12.2, hm12.1 или hm12.2.");
            return;
        }

        switch (args[0])
        {
            case "12.1":
                Dz10.AccountComparison.Demo.Run();
                break;
            case "12.2":
                Dz10.Fractions.Demo.Run();
                break;
            case "hm12.1":
                Dz10.ComplexNumbers.Demo.Run();
                break;
            case "hm12.2":
                Dz10.Books.Demo.Run();
                break;
            default:
                Console.WriteLine("Неизвестный номер задания.");
                break;
        }
    }
}
