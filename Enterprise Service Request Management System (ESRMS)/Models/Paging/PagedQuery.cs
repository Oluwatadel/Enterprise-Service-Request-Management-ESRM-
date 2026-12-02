namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;

public sealed class PagedQuery
{
    private const int MaximumPageSize = 100;
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? SearchTerm { get; init; }
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }

    // Service request filters; ignored by entity types that do not have these fields.
    public Guid? CategoryId { get; init; }
    public Guid? CreatorId { get; init; }
    public Guid? AssigneeId { get; init; }
    public Guid? AccessibleToUserId { get; init; }
    public Guid? DepartmentId { get; init; }
    public string? Status { get; init; }
    public string? Priority { get; init; }
    public bool? IsActive { get; init; }

    public void Validate()
    {
        if (PageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(PageNumber), "Page number must be at least 1.");
        }

        if (PageSize < 1 || PageSize > MaximumPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(PageSize), $"Page size must be between 1 and {MaximumPageSize}.");
        }
    }
}
