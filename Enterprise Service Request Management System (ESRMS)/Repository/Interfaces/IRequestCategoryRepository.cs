using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
public interface IRequestCategoryRepository
{
    Task<RequestCategory?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<RequestCategory>> GetPagedAsync(PagedQuery query, CancellationToken ct = default);
    Task AddAsync(RequestCategory entity, CancellationToken ct = default);
    void Update(RequestCategory entity);
    void Delete(RequestCategory entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
