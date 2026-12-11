using Dz10.Buildings;

namespace Dz10.BuildingDemo;

class Program
{
    static void Main()
    {
        Console.WriteLine("Домашнее задание 11.1.");
        Console.WriteLine("Фабрика зданий. Ввод не требуется.");

        Building first = Creator.CreateBuild();
        Building second = Creator.CreateBuild(30, 10, 80, 2);

        Console.WriteLine($"Здание {first.GetNumber()}: высота {first.GetHeight()} м.");
        Console.WriteLine($"Здание {second.GetNumber()}: высота {second.GetHeight()} м.");
        Console.WriteLine($"Высота этажа: {second.GetFloorHeight()} м.");
        Console.WriteLine($"Квартир в подъезде: {second.GetApartmentsPerEntrance()}.");
        Console.WriteLine($"Квартир на этаже одного подъезда: {second.GetApartmentsPerFloor()}.");

        int number = first.GetNumber();
        Console.WriteLine($"Здание {number} удалено: {Creator.RemoveBuild(number)}");
        Console.WriteLine($"Здание отсутствует в фабрике: {Creator.FindBuild(number) == null}");
    }
}
