namespace EEMS.Expense.Application.Interfaces;

public interface IAuthService
{
    string GenerateToken(User user);
    ICurrentUser ParseUserFromJwt();
}