namespace EEMS.Notification.Infrastructure.Email;

public class FakeMailService : IEmailService
{
    public Task Send(string recipient, string title, string body)
    {
        System.Console.WriteLine($"""
        -----------------------------------------------------------------------------
        Fake Email Sent
        Target: {recipient}
        Title : {title}
        Body  : {body}
        -----------------------------------------------------------------------------
        """);
        return Task.CompletedTask;
    }

    public Task Send(string[] recipients, string title, string body)
    {
        System.Console.WriteLine($"""
        -----------------------------------------------------------------------------
        Fake Email Sent
        Target: {string.Join(", ", recipients)}
        Title : {title}
        Body  : {body}
        -----------------------------------------------------------------------------
        """);
        return Task.CompletedTask;
    }
}
