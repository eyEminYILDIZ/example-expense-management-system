namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Expenses;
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

    public Task<(List<ExpenseRoot> Items, int TotalCount)> GetAll(ExpenseFilters? filters, int skip, int take, CancellationToken cancellationToken)
    {
        var currentUser = _authService.ParseUserFromJwt();
        var query = _context.ExpenseRoots
                        .Include(e => e.RequestedBy)
                        .AsQueryable();


        if (!currentUser.HasRole(Constants.AdminRole) && !currentUser.HasRole(Constants.HrRole))
        {
            query = query.Where(e => e.RequestedById == currentUser.Id);
        }

        return ToPage(query, filters, skip, take, cancellationToken);
    }

    public Task<(List<ExpenseRoot> Items, int TotalCount)> GetPendings(ExpenseFilters? filters, int skip, int take, CancellationToken cancellationToken)
    {
        var currentUser = _authService.ParseUserFromJwt();
        var isHr = currentUser.HasRole(Constants.HrRole);
        var isAdmin = currentUser.HasRole(Constants.AdminRole);

        // index 0 is the HR approval, index 1 is the Admin approval (only after HR has approved)
        var query = _context.ExpenseRoots
                       .Where(e => e.ExpenseStatus == ExpenseStatus.Pending)
                       .Where(e => (isHr && e.Approvals.Any(a => a.Index == 0 && a.ApprovalStatus == ApprovalStatus.Pending))
                                || (isAdmin && e.Approvals.Any(a => a.Index == 0 && a.ApprovalStatus == ApprovalStatus.Approved)
                                            && e.Approvals.Any(a => a.Index == 1 && a.ApprovalStatus == ApprovalStatus.Pending)));

        return ToPage(query, filters, skip, take, cancellationToken);
    }

    private static async Task<(List<ExpenseRoot> Items, int TotalCount)> ToPage(
        IQueryable<ExpenseRoot> query, ExpenseFilters? filters, int skip, int take, CancellationToken cancellationToken)
    {
        if (filters?.MinDate is { } minDate)
        {
            var from = minDate.ToDateTime(TimeOnly.MinValue);
            query = query.Where(e => e.RequestDate >= from);
        }

        if (filters?.MaxDate is { } maxDate)
        {
            var to = maxDate.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(e => e.RequestDate <= to);
        }

        if (filters?.CategoryId is { } categoryId)
        {
            query = query.Where(e => e.CategoryId == categoryId);
        }

        if (filters?.Status is { } status)
        {
            query = query.Where(e => e.ExpenseStatus == status);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(e => e.RequestDate)
                               .ThenByDescending(e => e.Id)
                               .Skip(skip)
                               .Take(take)
                               .ToListAsync(cancellationToken);

        return (items, totalCount);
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