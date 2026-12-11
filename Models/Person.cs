namespace Dz10.Tasks;

class Person : IHobbyListener
{
    private string name;
    private string hobbyEvent;
    private string reaction;

    public Person(string name, string hobbyEvent, string reaction)
    {
        this.name = name;
        this.hobbyEvent = hobbyEvent;
        this.reaction = reaction;
    }

    public void React(string eventName)
    {
        if (eventName == hobbyEvent)
        {
            Console.WriteLine($"{name}: {reaction}");
        }
    }
}
