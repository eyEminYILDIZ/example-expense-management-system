using EEMS.Expense.Application.Temporary;

namespace EEMS.Expense.Application.Expenses.Submit;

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
        var expense = await _unitOfWork.ExpenseRepository.GetById(request.Id);

        if (expense == null)
            throw new CustomValidationException("Expense not found");

        if (expense.ExpenseStatus != ExpenseStatus.Draft)
            throw new CustomValidationException("Expense must be in Draft status to be submitted.");

        var firstApproval = new ExpenseApproval()
        {
            TenantId = expense.TenantId,
            ExpenseRootId = expense.Id,
            Index = 0,
            ApprovalStatus = ApprovalStatus.Pending,
        };
        _unitOfWork.ExpenseRepository.CreateApproval(firstApproval);

        // currency conversations
        var convertedAmount = expense.Amount;
        switch (expense.Currency)
        {
            case Currency.EUR:
                convertedAmount = expense.Amount * 55;
                break;
            case Currency.USD:
                convertedAmount = expense.Amount * 50;
                break;
            case Currency.TRY:
            default:
                convertedAmount = expense.Amount;
                break;
        }

        // Apply specific business rule for expenses in TRY over 5000
        if (convertedAmount > 5000 && expense.Currency == Currency.TRY)
        {
            // add new approval for admin level
            var adminApproval = new ExpenseApproval()
            {
                TenantId = expense.TenantId,
                ExpenseRootId = expense.Id,
                Index = 1,
                ApprovalStatus = ApprovalStatus.Pending,
            };
            _unitOfWork.ExpenseRepository.CreateApproval(adminApproval);
        }

        // change status of expense as pending
        expense.ExpenseStatus = ExpenseStatus.Pending;
        _unitOfWork.ExpenseRepository.Update(expense);

        // create domain event 
        var domainEvent = new DomainEvent()
        {
            Name = ExpenseEvents.ExpenseSubmitted,
            PrimaryEntityId = expense.Id,
            CreatedAt = DateTime.UtcNow,
            CreatedById = currentUser.Id
        };
        _unitOfWork.DomainEventRepository.Create(domainEvent);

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
