namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

public class ExpenseRepository : IExpenseRepository
{
    private readonly ExpenseDbContext _context;
    private readonly IAuthService _authService;

    public ExpenseRepository(ExpenseDbContext context, IAuthService authService)
    {
        _context = context;
        _authService = authService;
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
        var currentUser = _authService.ParseUserFromJwt();
        var query = _context.ExpenseRoots
                        .Include(e => e.RequestedBy)
                        .AsQueryable();


        if (!currentUser.HasRole(Constants.AdminRole) && !currentUser.HasRole(Constants.HrRole))
        {
            query = query.Where(e => e.RequestedById == currentUser.Id);
        }

        return query.ToListAsync();
    }

    public Task<List<ExpenseRoot>> GetPendings()
    {
        var currentUser = _authService.ParseUserFromJwt();
        var isHr = currentUser.HasRole(Constants.HrRole);
        var isAdmin = currentUser.HasRole(Constants.AdminRole);

        // index 0 is the HR approval, index 1 is the Admin approval (only after HR has approved)
        return _context.ExpenseRoots
                       .Where(e => e.ExpenseStatus == ExpenseStatus.Pending)
                       .Where(e => (isHr && e.Approvals.Any(a => a.Index == 0 && a.ApprovalStatus == ApprovalStatus.Pending))
                                || (isAdmin && e.Approvals.Any(a => a.Index == 0 && a.ApprovalStatus == ApprovalStatus.Approved)
                                            && e.Approvals.Any(a => a.Index == 1 && a.ApprovalStatus == ApprovalStatus.Pending)))
                       .ToListAsync();
    }

    public async Task<ExpenseRoot> GetById(Guid id)
    {
        var currentUser = _authService.ParseUserFromJwt();
        var query = _context.ExpenseRoots.Include(e => e.Approvals)
                                          .Include(e => e.RequestedBy)
                                          .Where(e => e.Id == id);

        if (!currentUser.HasRole(Constants.AdminRole) && !currentUser.HasRole(Constants.HrRole))
        {
            query = query.Where(e => e.RequestedById == currentUser.Id);
        }

        return await query.FirstOrDefaultAsync();
    }

    public async Task<ExpenseRoot> GetByIdForTenant(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        // only the tenant filter is dropped (soft delete stays), so the tenant is checked here
        return await _context.ExpenseRoots
                             .IgnoreQueryFilters([ExpenseDbContext.TenantFilter])
                             .Include(e => e.Approvals)
                             .Include(e => e.RequestedBy)
                             .Where(e => e.TenantId == tenantId && e.Id == id)
                             .FirstOrDefaultAsync(cancellationToken);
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