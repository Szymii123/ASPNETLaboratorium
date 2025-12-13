namespace MyWebApplication.Models;

public class CurrentDateTimeProvider : IDateTimeProvider
{
    public DateTime GetCurrent()
    {
        return DateTime.Now;
    }
}