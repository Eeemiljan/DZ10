namespace Dz10.Tasks;

delegate void HobbyEventHandler(string eventName);

class HobbyEvents
{
    public event HobbyEventHandler? EventPublished;

    public void Publish(string eventName)
    {
        if (EventPublished != null)
        {
            EventPublished(eventName);
        }
    }
}
