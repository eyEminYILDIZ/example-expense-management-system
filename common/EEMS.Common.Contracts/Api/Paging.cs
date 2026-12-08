using FluentValidation;

namespace EEMS.Common.Contracts.Api;

// request body of list endpoints
public abstract class PagedRequest
{
    public int CurrentPage { get; set; } = 1;
    public int PerPageCount { get; set; } = 10;

    public int Skip => (CurrentPage - 1) * PerPageCount;
}

// goes into ApiResponse.Data
public record PagedResponse<T>(List<T> Items, int CurrentPage, int PerPageCount, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PerPageCount);
}

public abstract class PagedRequestValidator<T> : AbstractValidator<T> where T : PagedRequest
{
    protected PagedRequestValidator()
    {
        RuleFor(x => x.CurrentPage).InclusiveBetween(1, 1_000_000);
        RuleFor(x => x.PerPageCount).InclusiveBetween(1, 100);
    }
}
