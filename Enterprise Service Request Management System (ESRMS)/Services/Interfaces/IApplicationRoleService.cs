using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

public interface IApplicationRoleService
{
    Task<ApplicationRole> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApplicationRole> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<PagedResult<ApplicationRoleDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default);
    Task<ApplicationRole> CreateAsync(ApplicationRole entity, CancellationToken cancellationToken = default);
    Task<ApplicationRole> UpdateAsync(Guid id, ApplicationRole entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetPermissionsAsync(string roleName, CancellationToken cancellationToken = default);
    Task AddPermissionAsync(string roleName, string permission, CancellationToken cancellationToken = default);
    Task RemovePermissionAsync(string roleName, string permission, CancellationToken cancellationToken = default);
}
