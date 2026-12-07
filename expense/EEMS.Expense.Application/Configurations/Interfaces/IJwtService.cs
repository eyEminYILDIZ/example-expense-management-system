namespace EEMS.Expense.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
    ICurrentUser ParseUserFromJwt();
}