using EEMS.Expense.Application.Temporary;

namespace EEMS.Expense.Application.Expenses.Approve;

public class Handler : IRequestHandler<Command, Result<CommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<CommandResponse>> Handle(Command request, CancellationToken cancellationToken)
    {
        var expense = await _unitOfWork.ExpenseRepository.GetById(request.ExpenseRootId);

        // detect next approval and change approval status
        var nextApproval = expense.Approvals.OrderBy(a => a.Index).FirstOrDefault(a => a.ApprovalStatus == ApprovalStatus.Pending);
        if (nextApproval != null)
        {
            nextApproval.ApprovalStatus = request.ApprovalStatus;
            nextApproval.UserMessage = request.UserMessage;
            nextApproval.ApprovalDate = DateTime.UtcNow;
            nextApproval.ApprovedById = SharedData.CommercialBank_HrUserId;
            _unitOfWork.ExpenseRepository.Update(expense);
        }

        // detect expense root status
        if (request.ApprovalStatus == ApprovalStatus.Rejected)
        {
            expense.ExpenseStatus = ExpenseStatus.Rejected;
            _unitOfWork.ExpenseRepository.Update(expense);
        }
        else if (expense.Approvals.All(a => a.ApprovalStatus == ApprovalStatus.Approved))
        {
            expense.ExpenseStatus = ExpenseStatus.Approved;
            _unitOfWork.ExpenseRepository.Update(expense);
        }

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
