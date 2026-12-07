namespace EEMS.Expense.Application.Users.Login;

public class Handler : IRequestHandler<Command, Result<CommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthService _jwtService;

    public Handler(IUnitOfWork unitOfWork, IAuthService jwtService)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
    }

    public async Task<Result<CommandResponse>> Handle(Command request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.UserRepository.GetByEmail(request.Email);

        if (user == null)
            throw new CustomValidationException("User not found.");

        var jwtToken = _jwtService.GenerateToken(user);

        return new CommandResponse
        {
            Id = user.Id,
            TenantId = user.TenantId,
            Email = user.Email,
            DisplayName = user.DisplayName,
            JwtToken = jwtToken
        };
    }
}
