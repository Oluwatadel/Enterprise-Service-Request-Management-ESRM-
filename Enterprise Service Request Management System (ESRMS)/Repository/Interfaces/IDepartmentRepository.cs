using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
public interface IDepartmentRepository
{
    Task<Department?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<Department>> GetPagedAsync(PagedQuery query, CancellationToken ct = default);
    Task AddAsync(Department entity, CancellationToken ct = default);
    void Update(Department entity);
    void Delete(Department entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
