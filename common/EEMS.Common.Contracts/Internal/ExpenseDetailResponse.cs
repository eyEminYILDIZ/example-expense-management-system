using System.Text.Json.Serialization;
using EEMS.Common.Contracts.Enums;

namespace EEMS.Common.Contracts.Internal;

// response of GET /_internal/expenses/detail, shared with the calling services
public class ExpenseDetailResponse
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public double Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    [JsonConverter(typeof(JsonStringEnumConverter<ExpenseStatus>))]
    public ExpenseStatus ExpenseStatus { get; set; }

    public UserResponse RequestedBy { get; set; } = new UserResponse();
    public List<ApprovalResponse> Approvals { get; set; } = new List<ApprovalResponse>();

    public class ApprovalResponse
    {
        public string ApprovalStatus { get; set; } = string.Empty;
        public string UserMessage { get; set; } = string.Empty;
        public DateTime? ApprovalDate { get; set; }
    }

    public class UserResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
    }
}
