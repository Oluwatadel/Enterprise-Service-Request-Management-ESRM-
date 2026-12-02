using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

public interface IDepartmentService
{
    Task<Department> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<DepartmentDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default);
    Task<Department> CreateAsync(Department entity, CancellationToken cancellationToken = default);
    Task<Department> UpdateAsync(Guid id, Department entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
