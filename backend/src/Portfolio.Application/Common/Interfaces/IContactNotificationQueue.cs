namespace Portfolio.Application.Common.Interfaces;

public interface IContactNotificationQueue
{
    void Enqueue(string name, string email, string subject, string message);
}
