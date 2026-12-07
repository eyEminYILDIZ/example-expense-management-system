namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Interfaces;
using EEMS.Expense.Application.Temporary;
using Microsoft.EntityFrameworkCore;

public class ExpenseRepository : IExpenseRepository
{
    private readonly ExpenseDbContext _context;
    private readonly IAuthService _jwtService;

    public ExpenseRepository(ExpenseDbContext context, IAuthService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public void Create(ExpenseRoot expense)
    {
        _context.ExpenseRoots.Add(expense);
    }

    // soft delete
    public void Delete(ExpenseRoot expense)
    {
        expense.IsDeleted = true;
        _context.ExpenseRoots.Update(expense);
    }

    public Task<List<ExpenseRoot>> GetAll()
    {
        var currentUser = _jwtService.ParseUserFromJwt();
        var query = _context.ExpenseRoots
                        .Include(e => e.RequestedBy)
                        .Where(e => !e.IsDeleted);


        if (!currentUser.HasRole(Constants.AdminRole) && !currentUser.HasRole(Constants.HrRole))
        {
            query = query.Where(e => e.RequestedById == currentUser.Id);
        }

        return query.ToListAsync();
    }

    public async Task<ExpenseRoot> GetById(Guid id)
    {
        var currentUser = _jwtService.ParseUserFromJwt();
        var query = _context.ExpenseRoots.Include(e => e.Approvals)
                                          .Include(e => e.RequestedBy)
                                          .Where(e => e.Id == id);

        if (!currentUser.HasRole(Constants.AdminRole) && !currentUser.HasRole(Constants.HrRole))
        {
            query = query.Where(e => e.RequestedById == currentUser.Id);
        }

        return await query.FirstOrDefaultAsync();
    }

    public async Task<List<ExpenseRoot>> GetByUserId(Guid userId)
    {
        return await _context.ExpenseRoots
                             .Include(e => e.Approvals)
                             .Include(e => e.RequestedBy)
                             .Where(e => e.RequestedById == userId)
                             .ToListAsync();
    }

    public void Update(ExpenseRoot expense)
    {
        _context.ExpenseRoots.Update(expense);
    }

    // APPROVALS

    public void CreateApproval(ExpenseApproval approval)
    {
        _context.ExpenseApprovals.Add(approval);
    }

    public void UpdateApproval(ExpenseApproval approval)
    {
        _context.ExpenseApprovals.Update(approval);
    }

    public void DeleteApproval(ExpenseApproval approval)
    {
        _context.ExpenseApprovals.Remove(approval);
    }

    public async Task<List<ExpenseApproval>> GetApprovalsByExpenseId(Guid expenseId)
    {
        return await _context.ExpenseApprovals
                             .Where(a => a.ExpenseRootId == expenseId)
                             .ToListAsync();
    }
}