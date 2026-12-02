using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

public interface IRequestCategoryService
{
    Task<RequestCategory> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<RequestCategoryDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default);
    Task<RequestCategory> CreateAsync(RequestCategory entity, CancellationToken cancellationToken = default);
    Task<RequestCategory> UpdateAsync(Guid id, RequestCategory entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
