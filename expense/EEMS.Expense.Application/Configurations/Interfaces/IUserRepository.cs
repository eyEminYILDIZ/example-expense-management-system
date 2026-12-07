namespace EEMS.Expense.Application.Interfaces;

public interface IUserRepository
{
    void Create(User user);
    Task<User> GetById(Guid id);
    void Update(User user);
    void Delete(User user);
    Task<List<User>> GetAll();
    Task<List<User>> GetByUserId(Guid userId);
    Task<User> GetByEmail(string email);
}