using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;

public sealed class RequestStatusHistoryService(IRequestStatusHistoryRepository repository) : IRequestStatusHistoryService
{
    public async Task<RequestStatusHistory> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Status history '{id}' was not found.");
    }

    public async Task<PagedResult<RequestStatusHistoryDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        var page = await repository.GetPagedAsync(query, cancellationToken);
        var items = page.Items.Select(history => new RequestStatusHistoryDto(
            history.Id,
            history.ServiceRequestId,
            history.PreviousStatus,
            history.NewStatus,
            history.ChangedById,
            history.Reason,
            history.CreatedAt)).ToList();

        return new PagedResult<RequestStatusHistoryDto>(items, page.PageNumber, page.PageSize, page.TotalCount);
    }

    public Task<IReadOnlyList<RequestStatusHistory>> GetByRequestAsync(Guid requestId, CancellationToken cancellationToken = default)
    {
        return repository.GetByRequestAsync(requestId, cancellationToken);
    }

    public async Task<RequestStatusHistory> CreateAsync(RequestStatusHistory entity, CancellationToken cancellationToken = default)
    {
        await repository.AddAsync(entity, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return entity;
    }
}
