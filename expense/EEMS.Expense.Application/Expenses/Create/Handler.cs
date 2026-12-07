using EEMS.Expense.Application.Temporary;

namespace EEMS.Expense.Application.Expenses.Create;

public class Handler : IRequestHandler<Command, Result<CommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthService _authService;

    public Handler(IUnitOfWork unitOfWork, IAuthService authService)
    {
        _unitOfWork = unitOfWork;
        _authService = authService;
    }

    public async Task<Result<CommandResponse>> Handle(Command request, CancellationToken cancellationToken)
    {
        var currentUser = _authService.ParseUserFromJwt();
        var expense = new ExpenseRoot()
        {
            Amount = request.Amount,
            Currency = request.Currency,
            Description = request.Description,
            CategoryId = request.CategoryId,
            RequestDate = DateTime.UtcNow,
            ExpenseStatus = ExpenseStatus.Draft,
            TenantId = currentUser.TenantId,
            RequestedById = currentUser.Id,
        };

        _unitOfWork.ExpenseRepository.Create(expense);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CommandResponse
        {
            Id = expense.Id,
            Amount = expense.Amount,
            Currency = expense.Currency,
            Description = expense.Description,
            ExpenseStatus = expense.ExpenseStatus
        };
    }
}
