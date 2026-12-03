using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;

public sealed class DashboardViewModel
{
    public string GreetingName { get; init; } = string.Empty;
    public bool IsAdministrator { get; init; }
    public int TotalRequests { get; init; }
    public int OpenRequests { get; init; }
    public int InProgressRequests { get; init; }
    public int CompletedRequests { get; init; }
    public IReadOnlyList<ServiceRequestDto> RecentRequests { get; init; } = [];
    public IReadOnlyList<DepartmentPeopleAnalyticsDto> PeopleByDepartment { get; init; } = [];
    public IReadOnlyList<RequestCategoryAnalyticsDto> RequestsByCategory { get; init; } = [];
    public IReadOnlyList<RequestDepartmentAnalyticsDto> RequestsByDepartment { get; init; } = [];
    public IReadOnlyList<MonthlyRequestAnalyticsDto> MonthlyRequests { get; init; } = [];
}
