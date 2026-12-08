namespace EEMS.Expense.Application.Users.List;

public class Query : PagedRequest, IRequest<Result<PagedResponse<QueryResponse>>>
{}

public class QueryResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string DisplayName { get; set; }
    public string Email { get; set; }
    public List<string> Roles { get; set; }
}

