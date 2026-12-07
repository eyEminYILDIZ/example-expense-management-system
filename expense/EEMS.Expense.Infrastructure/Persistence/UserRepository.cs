namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

public class UserRepository : IUserRepository
{
    private readonly ExpenseDbContext _context;
    private readonly IAuthService _jwtService;

    public UserRepository(ExpenseDbContext context, IAuthService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public void Create(User user)
    {
        _context.Users.Add(user);
    }

    // soft delete
    public void Delete(User user)
    {
        user.IsDeleted = true;
        _context.Users.Update(user);
    }

    public Task<List<User>> GetAll()
    {
        return _context.Users
                        .Include(u => u.RoleBindings).ThenInclude(rb => rb.Role)
                        .Where(u => !u.IsDeleted)
                        .ToListAsync();
    }

    public async Task<User> GetById(Guid id)
    {
        return await _context.Users
                                .Include(u => u.RoleBindings).ThenInclude(rb => rb.Role)
                                .Where(u => u.Id == id && !u.IsDeleted)
                                .FirstOrDefaultAsync();
    }

    public async Task<List<User>> GetByUserId(Guid userId)
    {
        return await _context.Users
                             .Where(u => u.Id == userId && !u.IsDeleted)
                             .ToListAsync();
    }
    public async Task<User> GetByEmail(string email)
    {
        return await _context.Users
                                .Include(u => u.RoleBindings).ThenInclude(rb => rb.Role)
                                .Where(u => u.Email == email.ToLowerInvariant() && !u.IsDeleted)
                                .FirstOrDefaultAsync();
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
    }
}