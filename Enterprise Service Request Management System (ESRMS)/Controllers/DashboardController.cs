using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Constants;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Controllers;

[Authorize]
public sealed class DashboardController(
    IServiceRequestService requestService,
    IApplicationUserService userService,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    [HasPermission(Permissions.Requests.Read)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var scope = GetRequestScope(user);
        var total = await requestService.GetPagedAsync(scope, cancellationToken);
        var open = await requestService.GetPagedAsync(WithStatus(scope, RequestStatus.Open), cancellationToken);
        var inProgress = await requestService.GetPagedAsync(WithStatus(scope, RequestStatus.InProgress), cancellationToken);
        var completed = await requestService.GetPagedAsync(WithStatus(scope, RequestStatus.Completed), cancellationToken);
        var recent = await requestService.GetPagedAsync(WithPageSize(scope, 6), cancellationToken);
        var isAdministrator = User.IsInRole(RoleNames.Administrator);

        IReadOnlyList<DepartmentPeopleAnalyticsDto> peopleByDepartment = [];
        IReadOnlyList<RequestCategoryAnalyticsDto> requestsByCategory = [];
        IReadOnlyList<RequestDepartmentAnalyticsDto> requestsByDepartment = [];
        IReadOnlyList<MonthlyRequestAnalyticsDto> monthlyRequests = [];

        if (isAdministrator)
        {
            peopleByDepartment = await userService.GetPeopleCountsByDepartmentAsync(cancellationToken);
            requestsByCategory = await requestService.GetRequestCountsByCategoryAsync(cancellationToken);
            requestsByDepartment = await requestService.GetRequestCountsByRequesterDepartmentAsync(cancellationToken);
            monthlyRequests = await requestService.GetMonthlyRequestCountsAsync(12, cancellationToken);
        }

        return View(new DashboardViewModel
        {
            GreetingName = user.FirstName,
            IsAdministrator = isAdministrator,
            TotalRequests = total.TotalCount,
            OpenRequests = open.TotalCount,
            InProgressRequests = inProgress.TotalCount,
            CompletedRequests = completed.TotalCount,
            RecentRequests = recent.Items,
            PeopleByDepartment = peopleByDepartment,
            RequestsByCategory = requestsByCategory,
            RequestsByDepartment = requestsByDepartment,
            MonthlyRequests = monthlyRequests
        });
    }

    private PagedQuery GetRequestScope(ApplicationUser user)
    {
        if (User.IsInRole(RoleNames.Administrator))
        {
            return new PagedQuery { PageSize = 1 };
        }

        return new PagedQuery { PageSize = 1, AccessibleToUserId = user.Id };
    }

    private static PagedQuery WithStatus(PagedQuery scope, RequestStatus status) => new()
    {
        PageSize = 1,
        AccessibleToUserId = scope.AccessibleToUserId,
        CreatorId = scope.CreatorId,
        DepartmentId = scope.DepartmentId,
        Status = status.ToString()
    };

    private static PagedQuery WithPageSize(PagedQuery scope, int pageSize) => new()
    {
        PageSize = pageSize,
        AccessibleToUserId = scope.AccessibleToUserId,
        CreatorId = scope.CreatorId,
        DepartmentId = scope.DepartmentId
    };
}
