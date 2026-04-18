using Hangfire;
using Portfolio.Application.Common.Interfaces;

namespace Portfolio.Infrastructure.Jobs;

public class HangfireContactNotificationQueue : IContactNotificationQueue
{
    public void Enqueue(string name, string email, string subject, string message) =>
        BackgroundJob.Enqueue<ContactNotificationJob>(j => j.SendAsync(name, email, subject, message));
}
