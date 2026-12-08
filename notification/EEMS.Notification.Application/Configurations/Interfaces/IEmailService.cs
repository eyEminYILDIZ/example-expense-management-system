namespace EEMS.Notification.Application.Interfaces;

public interface IEmailService
{
    Task Send(string recipient, string title, string body);
    Task Send(string[] recipients, string title, string body);
}
