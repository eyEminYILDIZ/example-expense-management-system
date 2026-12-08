using System.Net;
using System.Net.Http.Json;
using EEMS.Common.Contracts.Internal;

namespace EEMS.Notification.Infrastructure.Expense;

public class ExpenseApiClient(HttpClient httpClient) : IExpenseApiClient
{
    public async Task<ExpenseDetailResponse?> GetExpenseDetail(Guid tenantId, Guid expenseId, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(
            $"{ApiKeyDefaults.RoutePrefix}/expenses/detail?tenantId={tenantId}&id={expenseId}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<Envelope<ExpenseDetailResponse>>(cancellationToken);
        return body?.Data ?? throw new InvalidOperationException("Expense API returned an empty response.");
    }

    public async Task<List<RoleUserResponse>> ListRoleUsers(Guid tenantId, string role, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(
            $"{ApiKeyDefaults.RoutePrefix}/users/list-role-users?tenantId={tenantId}&role={Uri.EscapeDataString(role)}", cancellationToken);

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<Envelope<List<RoleUserResponse>>>(cancellationToken);
        return body?.Data ?? throw new InvalidOperationException("Expense API returned an empty response.");
    }

    private record Envelope<T>(T? Data);
}
