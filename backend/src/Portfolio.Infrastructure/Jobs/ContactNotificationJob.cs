using Hangfire;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Infrastructure.Email;

namespace Portfolio.Infrastructure.Jobs;

public class ContactNotificationJob(
    IEmailSender emailSender,
    IOptions<EmailOptions> emailOptions,
    ILogger<ContactNotificationJob> logger)
{
    private readonly EmailOptions _email = emailOptions.Value;

    [AutomaticRetry(Attempts = 3)]
    public async Task SendAsync(string name, string email, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(_email.ToEmail))
        {
            logger.LogWarning("Email ToEmail not configured; skipping notification");
            return;
        }

        var body = $"<p><strong>De:</strong> {System.Net.WebUtility.HtmlEncode(name)} &lt;{System.Net.WebUtility.HtmlEncode(email)}&gt;</p>" +
                   $"<p><strong>Asunto:</strong> {System.Net.WebUtility.HtmlEncode(subject)}</p>" +
                   $"<p>{System.Net.WebUtility.HtmlEncode(message).Replace("\n", "<br/>")}</p>";
        await emailSender.SendAsync(_email.ToEmail, $"[Portfolio] {subject}", body).ConfigureAwait(false);
    }
}
