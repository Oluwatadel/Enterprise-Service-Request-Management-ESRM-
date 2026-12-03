using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
public interface IServiceRequestRepository
{
    Task<ServiceRequest?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ServiceRequest?> GetWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<ServiceRequest>> GetPagedAsync(PagedQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<RequestCategoryAnalyticsDto>> GetRequestCountsByCategoryAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RequestDepartmentAnalyticsDto>> GetRequestCountsByRequesterDepartmentAsync(CancellationToken ct = default);
    Task<IReadOnlyList<MonthlyRequestAnalyticsDto>> GetMonthlyRequestCountsAsync(
        DateTime fromInclusive,
        DateTime toExclusive,
        CancellationToken ct = default);
    Task<IReadOnlyList<ServiceRequest>> GetByCreatorAsync(Guid creatorId, CancellationToken ct = default);
    Task<IReadOnlyList<ServiceRequest>> GetByAssigneeAsync(Guid assigneeId, CancellationToken ct = default);
    Task AddAsync(ServiceRequest entity, CancellationToken ct = default);
    void Update(ServiceRequest entity);
    void Delete(ServiceRequest entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
