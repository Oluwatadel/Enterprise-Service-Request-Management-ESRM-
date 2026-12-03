using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
public interface IApplicationUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<PagedResult<ApplicationUser>> GetPagedAsync(PagedQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<ApplicationUser>> GetByDepartmentAsync(Guid departmentId, CancellationToken ct = default);
    Task<IReadOnlyList<DepartmentPeopleAnalyticsDto>> GetPeopleCountsByDepartmentAsync(CancellationToken ct = default);
    Task AddAsync(ApplicationUser entity, CancellationToken ct = default);
    void Update(ApplicationUser entity);
    void Delete(ApplicationUser entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
