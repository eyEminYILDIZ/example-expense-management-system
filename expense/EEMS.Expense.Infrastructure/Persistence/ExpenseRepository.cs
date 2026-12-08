namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Expenses;
using EEMS.Expense.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

public class ExpenseRepository : Repository<ExpenseRoot>, IExpenseRepository
{
    private readonly IAuthService _authService;

    public ExpenseRepository(ExpenseDbContext context, IAuthService authService) : base(context)
    {
        _authService = authService;
    }

    // only Admin and HR can see other users' expenses
    protected override IQueryable<ExpenseRoot> Query()
    {
        var currentUser = _authService.GetCurrentUser();

        if (currentUser.HasRole(Constants.AdminRole) || currentUser.HasRole(Constants.HrRole))
            return Set;

        return Set.Where(e => e.RequestedById == currentUser.Id);
    }

    protected override IQueryable<ExpenseRoot> IncludeForDetail(IQueryable<ExpenseRoot> query) =>
        query.Include(e => e.Approvals).Include(e => e.RequestedBy);

    protected override IQueryable<ExpenseRoot> IncludeForList(IQueryable<ExpenseRoot> query) =>
        query.Include(e => e.RequestedBy);

    protected override IOrderedQueryable<ExpenseRoot> Order(IQueryable<ExpenseRoot> query) =>
        query.OrderByDescending(e => e.RequestDate).ThenByDescending(e => e.Id);

    public Task<(List<ExpenseRoot> Items, int TotalCount)> GetAll(ExpenseFilters? filters, int skip, int take, CancellationToken cancellationToken)
    {
        return ToPage(ApplyFilters(IncludeForList(Query()), filters), skip, take, cancellationToken);
    }

    public Task<(List<ExpenseRoot> Items, int TotalCount)> GetPendings(ExpenseFilters? filters, int skip, int take, CancellationToken cancellationToken)
    {
        var currentUser = _authService.GetCurrentUser();
        var isHr = currentUser.HasRole(Constants.HrRole);
        var isAdmin = currentUser.HasRole(Constants.AdminRole);

        // index 0 is the HR approval, index 1 is the Admin approval (only after HR has approved)
        var query = Set.Where(e => e.ExpenseStatus == ExpenseStatus.Pending)
                       .Where(e => (isHr && e.Approvals.Any(a => a.Index == 0 && a.ApprovalStatus == ApprovalStatus.Pending))
                                || (isAdmin && e.Approvals.Any(a => a.Index == 0 && a.ApprovalStatus == ApprovalStatus.Approved)
                                            && e.Approvals.Any(a => a.Index == 1 && a.ApprovalStatus == ApprovalStatus.Pending)));

        return ToPage(ApplyFilters(query, filters), skip, take, cancellationToken);
    }

    private static IQueryable<ExpenseRoot> ApplyFilters(IQueryable<ExpenseRoot> query, ExpenseFilters? filters)
    {
        if (filters == null)
        {
            return query;
        }

        if (filters.MinDate != null)
        {
            var from = filters.MinDate.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(e => e.RequestDate >= from);
        }

        if (filters.MaxDate != null)
        {
            var to = filters.MaxDate.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(e => e.RequestDate <= to);
        }

        if (filters.CategoryId != null)
        {
            var categoryId = filters.CategoryId.Value;
            query = query.Where(e => e.CategoryId == categoryId);
        }

        if (filters.Status != null)
        {
            var status = filters.Status.Value;
            query = query.Where(e => e.ExpenseStatus == status);
        }

        return query;
    }

    public async Task<ExpenseRoot> GetByIdForTenant(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        // only the tenant filter is dropped (soft delete stays), so the tenant is checked here
        return await Set.IgnoreQueryFilters([ExpenseDbContext.TenantFilter])
                        .Include(e => e.Approvals)
                        .Include(e => e.RequestedBy)
                        .Where(e => e.TenantId == tenantId && e.Id == id)
                        .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<ExpenseRoot>> GetByUserId(Guid userId)
    {
        return await Set.Include(e => e.Approvals)
                        .Include(e => e.RequestedBy)
                        .Where(e => e.RequestedById == userId)
                        .ToListAsync();
    }

    // APPROVALS

    public void CreateApproval(ExpenseApproval approval)
    {
        Context.ExpenseApprovals.Add(approval);
    }

    public void UpdateApproval(ExpenseApproval approval)
    {
        Context.Entry(approval).State = EntityState.Modified;
    }

    public void DeleteApproval(ExpenseApproval approval)
    {
        Context.ExpenseApprovals.Remove(approval);
    }

    public async Task<List<ExpenseApproval>> GetApprovalsByExpenseId(Guid expenseId)
    {
        return await Context.ExpenseApprovals
                            .Where(a => a.ExpenseRootId == expenseId)
                        .ToListAsync();
    }
}