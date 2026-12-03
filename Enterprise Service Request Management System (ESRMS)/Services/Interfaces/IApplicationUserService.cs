using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

public interface IApplicationUserService
{
    Task<ApplicationUser> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApplicationUser> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<PagedResult<ApplicationUserDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApplicationUser>> GetByDepartmentAsync(Guid departmentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DepartmentPeopleAnalyticsDto>> GetPeopleCountsByDepartmentAsync(CancellationToken cancellationToken = default);
    Task<ApplicationUser> CreateAsync(ApplicationUser entity, CancellationToken cancellationToken = default);
    Task<ApplicationUser> UpdateAsync(Guid id, ApplicationUser entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
