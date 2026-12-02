using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

public interface IRequestStatusHistoryService
{
    Task<RequestStatusHistory> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<RequestStatusHistoryDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RequestStatusHistory>> GetByRequestAsync(Guid requestId, CancellationToken cancellationToken = default);
    Task<RequestStatusHistory> CreateAsync(RequestStatusHistory entity, CancellationToken cancellationToken = default);
}
