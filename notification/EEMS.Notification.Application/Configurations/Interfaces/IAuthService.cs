namespace EEMS.Notification.Application.Interfaces;

public interface IAuthService
{
    ICurrentUser? ParseUserFromJwt();
}
