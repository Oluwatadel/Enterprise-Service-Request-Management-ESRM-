using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;

public sealed class ServiceRequestService(
    IServiceRequestRepository repository,
    IApplicationUserRepository users,
    IRequestStatusHistoryRepository statusHistoryRepository,
    IRequestCommentRepository commentRepository) : IServiceRequestService
{
    public async Task<ServiceRequest> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Service request '{id}' was not found.");
    }

    public async Task<ServiceRequest> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await repository.GetWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Service request '{id}' was not found.");
    }

    public async Task<PagedResult<ServiceRequestDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        var page = await repository.GetPagedAsync(query, cancellationToken);
        var items = page.Items.Select(request => new ServiceRequestDto(
            request.Id,
            request.Title,
            request.Description,
            request.CreatedById,
            request.AssignedToId,
            request.RequestCategoryId,
            request.RequestStatus,
            request.RequestPriority,
            request.CreatedAt,
            request.UpdatedAt)).ToList();

        return new PagedResult<ServiceRequestDto>(items, page.PageNumber, page.PageSize, page.TotalCount);
    }

    public Task<IReadOnlyList<RequestCategoryAnalyticsDto>> GetRequestCountsByCategoryAsync(
        CancellationToken cancellationToken = default)
    {
        return repository.GetRequestCountsByCategoryAsync(cancellationToken);
    }

    public Task<IReadOnlyList<RequestDepartmentAnalyticsDto>> GetRequestCountsByRequesterDepartmentAsync(
        CancellationToken cancellationToken = default)
    {
        return repository.GetRequestCountsByRequesterDepartmentAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MonthlyRequestAnalyticsDto>> GetMonthlyRequestCountsAsync(
        int months,
        CancellationToken cancellationToken = default)
    {
        if (months is < 1 or > 60)
        {
            throw new ArgumentOutOfRangeException(nameof(months), "The month count must be between 1 and 60.");
        }

        var currentMonth = DateTime.UtcNow;
        var toExclusive = new DateTime(currentMonth.Year, currentMonth.Month, 1).AddMonths(1);
        var fromInclusive = toExclusive.AddMonths(-months);
        var counts = await repository.GetMonthlyRequestCountsAsync(
            fromInclusive,
            toExclusive,
            cancellationToken);
        var countsByMonth = counts.ToDictionary(item => item.Month, item => item.RequestCount);

        return Enumerable.Range(0, months)
            .Select(offset =>
            {
                var month = fromInclusive.AddMonths(offset);
                return new MonthlyRequestAnalyticsDto(
                    month,
                    countsByMonth.GetValueOrDefault(month));
            })
            .ToList();
    }

    public Task<IReadOnlyList<ServiceRequest>> GetByCreatorAsync(Guid creatorId, CancellationToken cancellationToken = default)
    {
        return repository.GetByCreatorAsync(creatorId, cancellationToken);
    }

    public Task<IReadOnlyList<ServiceRequest>> GetByAssigneeAsync(Guid assigneeId, CancellationToken cancellationToken = default)
    {
        return repository.GetByAssigneeAsync(assigneeId, cancellationToken);
    }

    public async Task<ServiceRequest> CreateAsync(ServiceRequest entity, CancellationToken cancellationToken = default)
    {
        await repository.AddAsync(entity, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<ServiceRequest> AssignAsync(
        Guid requestId,
        Guid officerId,
        Guid changedById,
        string? comment = null,
        CancellationToken cancellationToken = default)
    {
        var request = await GetByIdAsync(requestId, cancellationToken);
        var officer = await users.GetByIdAsync(officerId, cancellationToken)
            ?? throw new NotFoundException($"User '{officerId}' was not found.");

        if (!officer.IsActive)
        {
            throw new DomainException("An inactive user cannot be assigned a request.");
        }

        if (await users.GetByIdAsync(changedById, cancellationToken) is null)
        {
            throw new NotFoundException($"User '{changedById}' was not found.");
        }

        var previousStatus = request.RequestStatus;
        request.Assign(officerId);
        var statusHistory = new RequestStatusHistory(
            request.Id,
            previousStatus,
            RequestStatus.Assigned,
            changedById);
        request.AddStatusHistory(statusHistory);
        await statusHistoryRepository.AddAsync(statusHistory, cancellationToken);

        await AddCommentIfProvidedAsync(request, comment, changedById, cancellationToken);

        await repository.SaveChangesAsync(cancellationToken);
        return request;
    }

    public async Task<ServiceRequest> ChangeStatusAsync(
        Guid requestId,
        RequestStatus newStatus,
        Guid changedById,
        string? reason,
        string? comment = null,
        CancellationToken cancellationToken = default)
    {
        var request = await GetByIdAsync(requestId, cancellationToken);
        if (await users.GetByIdAsync(changedById, cancellationToken) is null)
        {
            throw new NotFoundException($"User '{changedById}' was not found.");
        }

        var previousStatus = request.RequestStatus;
        request.ChangeStatus(newStatus);
        var statusHistory = new RequestStatusHistory(
            request.Id,
            previousStatus,
            newStatus,
            changedById,
            reason);
        request.AddStatusHistory(statusHistory);
        await statusHistoryRepository.AddAsync(statusHistory, cancellationToken);

        await AddCommentIfProvidedAsync(request, comment, changedById, cancellationToken);

        await repository.SaveChangesAsync(cancellationToken);
        return request;
    }

    public async Task<ServiceRequest> UpdateAsync(
        Guid id,
        ServiceRequest entity,
        CancellationToken cancellationToken = default)
    {
        if (id != entity.Id)
        {
            throw new DomainException("Service request ID mismatch.");
        }

        await GetByIdAsync(id, cancellationToken);
        entity.UpdatedAt = DateTime.UtcNow;
        repository.Update(entity);
        await repository.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var request = await GetByIdAsync(id, cancellationToken);
        repository.Delete(request);
        await repository.SaveChangesAsync(cancellationToken);
    }

    private async Task AddCommentIfProvidedAsync(
        ServiceRequest request,
        string? comment,
        Guid createdById,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(comment))
        {
            var requestComment = new RequestComment(comment.Trim(), request.Id, createdById);
            request.AddComment(requestComment);
            await commentRepository.AddAsync(requestComment, cancellationToken);
        }
    }
}
