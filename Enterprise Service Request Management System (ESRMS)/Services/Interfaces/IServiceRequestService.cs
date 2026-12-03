using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

public interface IServiceRequestService
{
    Task<ServiceRequest> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceRequest> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<ServiceRequestDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RequestCategoryAnalyticsDto>> GetRequestCountsByCategoryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RequestDepartmentAnalyticsDto>> GetRequestCountsByRequesterDepartmentAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MonthlyRequestAnalyticsDto>> GetMonthlyRequestCountsAsync(
        int months,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceRequest>> GetByCreatorAsync(Guid creatorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceRequest>> GetByAssigneeAsync(Guid assigneeId, CancellationToken cancellationToken = default);
    Task<ServiceRequest> CreateAsync(ServiceRequest entity, CancellationToken cancellationToken = default);
    Task<ServiceRequest> AssignAsync(
        Guid requestId,
        Guid officerId,
        Guid changedById,
        string? comment = null,
        CancellationToken cancellationToken = default);
    Task<ServiceRequest> ChangeStatusAsync(
        Guid requestId,
        Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum.RequestStatus newStatus,
        Guid changedById,
        string? reason,
        string? comment = null,
        CancellationToken cancellationToken = default);
    Task<ServiceRequest> UpdateAsync(Guid id, ServiceRequest entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
