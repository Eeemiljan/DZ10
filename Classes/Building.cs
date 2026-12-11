namespace Dz10.Buildings;

public class Building
{
    private static int lastNumber = 0;

    private int number;
    private double height = 3;
    private int floors = 1;
    private int apartments = 1;
    private int entrances = 1;

    private static int GenerateNumber()
    {
        lastNumber++;
        return lastNumber;
    }

    internal Building()
    {
        number = GenerateNumber();
    }

    public void SetData(double height, int floors, int apartments, int entrances)
    {
        if (height <= 0 || floors <= 0 || apartments <= 0 || entrances <= 0)
        {
            throw new Exception("Все параметры здания должны быть положительными.");
        }

        this.height = height;
        this.floors = floors;
        this.apartments = apartments;
        this.entrances = entrances;
    }

    public int GetNumber()
    {
        return number;
    }

    public double GetHeight()
    {
        return height;
    }

    public int GetFloors()
    {
        return floors;
    }

    public int GetApartments()
    {
        return apartments;
    }

    public int GetEntrances()
    {
        return entrances;
    }

    public double GetFloorHeight()
    {
        return height / floors;
    }

    public int GetApartmentsPerEntrance()
    {
        return apartments / entrances;
    }

    public int GetApartmentsPerFloor()
    {
        return apartments / entrances / floors;
    }

    internal Building(double height, int floors, int apartments, int entrances)
    {
        SetData(height, floors, apartments, entrances);
        number = GenerateNumber();
    }
}
