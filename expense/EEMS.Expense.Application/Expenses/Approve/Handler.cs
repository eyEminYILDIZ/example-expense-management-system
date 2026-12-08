namespace EEMS.Expense.Application.Expenses.Approve;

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
        var currentUser = _authService.GetCurrentUser();
        var expense = await _unitOfWork.ExpenseRepository.GetById(request.ExpenseRootId);

        if (expense == null)
            throw new CustomValidationException("Expense not found");

        if (expense.ExpenseStatus != ExpenseStatus.Pending)
            throw new CustomValidationException("Expense must be in Pending status to be approved.");

        // detect next approval and change approval status
        var nextApproval = expense.Approvals.OrderBy(a => a.Index).FirstOrDefault(a => a.ApprovalStatus == ApprovalStatus.Pending);
        if (nextApproval == null)
            throw new CustomValidationException("No pending approval found for this expense.");

        // role checks for approval levels
        if (nextApproval.Index == 0 && !currentUser.HasRole(Constants.HrRole))
            throw new CustomValidationException("Only HR personnel can approve the first level of approval.");
        else if (nextApproval.Index == 1 && !currentUser.HasRole(Constants.AdminRole))
            throw new CustomValidationException("Only Admin can approve the second level of approval.");

        nextApproval.ApprovalStatus = ApprovalStatus.Approved;
        nextApproval.UserMessage = request.UserMessage;
        nextApproval.ApprovalDate = DateTime.UtcNow;
        nextApproval.ApprovedById = currentUser.Id;
        _unitOfWork.ExpenseRepository.UpdateApproval(nextApproval);
        _unitOfWork.ExpenseRepository.Update(expense);

        // check the overall approval status of the expense
        if (expense.Approvals.All(a => a.ApprovalStatus == ApprovalStatus.Approved))
        {
            expense.ExpenseStatus = ExpenseStatus.Approved;
            _unitOfWork.ExpenseRepository.Update(expense);
        }

        // create domain event 
        var domainEvent = new DomainEvent()
        {
            Name = ExpenseEvents.ExpenseApproved,
            TenantId = expense.TenantId,
            PrimaryEntityId = expense.Id,
            SecondaryEntityId = nextApproval.Id,
            UserMessage = request.UserMessage,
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
