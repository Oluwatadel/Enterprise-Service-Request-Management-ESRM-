using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
public interface IRequestStatusHistoryRepository
{
    Task<RequestStatusHistory?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<RequestStatusHistory>> GetPagedAsync(PagedQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<RequestStatusHistory>> GetByRequestAsync(Guid requestId, CancellationToken ct = default);
    Task AddAsync(RequestStatusHistory entity, CancellationToken ct = default);
    void Update(RequestStatusHistory entity);
    void Delete(RequestStatusHistory entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
