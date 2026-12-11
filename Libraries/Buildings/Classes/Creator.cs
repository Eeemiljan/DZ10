using System.Collections;

namespace Dz10.Buildings;

public class Creator
{
    private static Hashtable buildings = new Hashtable();

    private Creator()
    {
    }

    public static Building CreateBuild()
    {
        return Register(new Building());
    }

    public static Building CreateBuild(double height, int floors, int apartments, int entrances)
    {
        return Register(new Building(height, floors, apartments, entrances));
    }

    private static Building Register(Building building)
    {
        buildings.Add(building.GetNumber(), building);
        return building;
    }

    public static Building? FindBuild(int number)
    {
        return buildings[number] as Building;
    }

    public static bool RemoveBuild(int number)
    {
        if (!buildings.ContainsKey(number))
        {
            return false;
        }

        buildings.Remove(number);
        return true;
    }
}
