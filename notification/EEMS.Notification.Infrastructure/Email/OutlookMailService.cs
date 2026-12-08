namespace EEMS.Notification.Infrastructure.Email;

public class OutlookMailService : IEmailService
{
    public Task Send(string recipient, string title, string body)
    {
        // Implement sending email to a single recipient using Outlook
        throw new NotImplementedException();
    }

    public Task Send(string[] recipients, string title, string body)
    {
        // Implement sending email to multiple recipients using Outlook
        throw new NotImplementedException();
    }
}
