namespace Dz10.Tasks;

class Student
{
    public string Name { get; }
    public string Group { get; }

    public Student(string name, string group)
    {
        Name = name;
        Group = group;
    }

    public string Key()
    {
        return Group + ";" + Name;
    }
}
