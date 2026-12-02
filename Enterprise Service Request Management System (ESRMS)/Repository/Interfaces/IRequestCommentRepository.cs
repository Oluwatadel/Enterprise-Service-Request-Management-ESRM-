using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
public interface IRequestCommentRepository
{
    Task<RequestComment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<RequestComment>> GetPagedAsync(PagedQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<RequestComment>> GetByRequestAsync(Guid requestId, CancellationToken ct = default);
    Task AddAsync(RequestComment entity, CancellationToken ct = default);
    void Update(RequestComment entity);
    void Delete(RequestComment entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
