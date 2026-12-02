using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
public interface IApplicationRoleRepository
{
    Task<PagedResult<ApplicationRole>> GetPagedAsync(PagedQuery query, CancellationToken ct = default);
}
