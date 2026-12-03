using System.Security.Claims;
using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Controllers;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Constants;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Controllers;

public sealed class RequestAccessControllerTests
{
    [Fact]
    public async Task Details_ForbidsAUserWhoIsNotRequesterAssigneeOrAdministrator()
    {
        var request = CreateRequest(Guid.NewGuid(), Guid.NewGuid());
        var viewer = CreateUser();
        var requestService = new Mock<IServiceRequestService>();
        requestService.Setup(item => item.GetWithDetailsAsync(request.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);
        var userManager = CreateUserManager();
        userManager.Setup(item => item.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(viewer);
        var controller = CreateController(requestService, new Mock<IRequestCategoryService>(), userManager, viewer);

        var result = await controller.Details(request.Id, CancellationToken.None);

        Assert.IsType<ForbidResult>(result);
        userManager.Verify(item => item.GetUsersInRoleAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Details_AllowsTheRequesterAndBuildsTheRequestModel()
    {
        var requester = CreateUser();
        var request = CreateRequest(requester.Id, Guid.NewGuid());
        var requestService = new Mock<IServiceRequestService>();
        requestService.Setup(item => item.GetWithDetailsAsync(request.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);
        var userManager = CreateUserManager();
        userManager.Setup(item => item.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(requester);
        userManager.Setup(item => item.GetUsersInRoleAsync(RoleNames.SupportOfficer))
            .ReturnsAsync(new List<ApplicationUser>());
        var controller = CreateController(requestService, new Mock<IRequestCategoryService>(), userManager, requester);

        var result = Assert.IsType<ViewResult>(await controller.Details(request.Id, CancellationToken.None));
        var model = Assert.IsType<RequestDetailsViewModel>(result.Model);

        Assert.Same(request, model.Request);
        Assert.Empty(model.AssignableOfficers);
        Assert.Empty(model.StatusChange.StatusOptions);
    }

    [Fact]
    public async Task Assign_AttachesOptionalCommentToTheAssignmentCommand()
    {
        var requester = CreateUser();
        var officer = CreateUser();
        var request = CreateRequest(requester.Id, Guid.NewGuid());
        var requestService = new Mock<IServiceRequestService>();
        requestService.Setup(item => item.GetWithDetailsAsync(request.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);
        requestService.Setup(item => item.AssignAsync(
                request.Id,
                officer.Id,
                requester.Id,
                "Please investigate the reported issue.",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);
        var userManager = CreateUserManager();
        userManager.Setup(item => item.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(requester);
        userManager.Setup(item => item.FindByIdAsync(officer.Id.ToString())).ReturnsAsync(officer);
        userManager.Setup(item => item.IsInRoleAsync(officer, RoleNames.SupportOfficer)).ReturnsAsync(true);
        var controller = CreateController(requestService, new Mock<IRequestCategoryService>(), userManager, requester);

        var result = await controller.Assign(
            request.Id,
            new RequestAssignViewModel
            {
                OfficerId = officer.Id,
                Comment = "Please investigate the reported issue."
            },
            CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(result);
        requestService.Verify(item => item.AssignAsync(
            request.Id,
            officer.Id,
            requester.Id,
            "Please investigate the reported issue.",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Assign_RejectsAnInactiveOrNonSupportOfficer()
    {
        var requester = CreateUser();
        var officer = CreateUser(isActive: false);
        var request = CreateRequest(requester.Id, Guid.NewGuid());
        var requestService = new Mock<IServiceRequestService>();
        requestService.Setup(item => item.GetWithDetailsAsync(request.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);
        var userManager = CreateUserManager();
        userManager.Setup(item => item.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(requester);
        userManager.Setup(item => item.FindByIdAsync(officer.Id.ToString())).ReturnsAsync(officer);
        userManager.Setup(item => item.IsInRoleAsync(officer, RoleNames.SupportOfficer)).ReturnsAsync(false);
        var controller = CreateController(requestService, new Mock<IRequestCategoryService>(), userManager, requester);

        await controller.Assign(request.Id, new RequestAssignViewModel { OfficerId = officer.Id }, CancellationToken.None);

        Assert.Equal("Choose an active support officer.", controller.TempData["Error"]);
        requestService.Verify(item => item.AssignAsync(
            It.IsAny<Guid>(),
            It.IsAny<Guid>(),
            It.IsAny<Guid>(),
            It.IsAny<string?>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Dashboard_LoadsAnalyticsOnlyForAdministrators()
    {
        var admin = CreateUser();
        var requests = new Mock<IServiceRequestService>();
        requests.Setup(item => item.GetPagedAsync(It.IsAny<PagedQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PagedQuery query, CancellationToken _) =>
                new PagedResult<ServiceRequestDto>([], query.PageNumber, query.PageSize, 3));
        requests.Setup(item => item.GetRequestCountsByCategoryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<RequestCategoryAnalyticsDto> { new("Network", 3) });
        requests.Setup(item => item.GetRequestCountsByRequesterDepartmentAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<RequestDepartmentAnalyticsDto> { new("Engineering", 3) });
        requests.Setup(item => item.GetMonthlyRequestCountsAsync(12, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<MonthlyRequestAnalyticsDto>());
        var users = new Mock<IApplicationUserService>();
        users.Setup(item => item.GetPeopleCountsByDepartmentAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DepartmentPeopleAnalyticsDto> { new("Engineering", 4) });
        var userManager = CreateUserManager();
        userManager.Setup(item => item.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(admin);
        var controller = new DashboardController(requests.Object, users.Object, userManager.Object);
        SetControllerContext(controller, admin, RoleNames.Administrator);

        var result = Assert.IsType<ViewResult>(await controller.Index(CancellationToken.None));
        var model = Assert.IsType<DashboardViewModel>(result.Model);

        Assert.True(model.IsAdministrator);
        Assert.Equal(3, model.TotalRequests);
        Assert.Equal(4, Assert.Single(model.PeopleByDepartment).PeopleCount);
        requests.Verify(item => item.GetMonthlyRequestCountsAsync(12, It.IsAny<CancellationToken>()), Times.Once);
        users.Verify(item => item.GetPeopleCountsByDepartmentAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Dashboard_SkipsOrganisationAnalyticsForNonAdministrator()
    {
        var employee = CreateUser();
        var requests = new Mock<IServiceRequestService>();
        requests.Setup(item => item.GetPagedAsync(It.IsAny<PagedQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PagedQuery query, CancellationToken _) =>
                new PagedResult<ServiceRequestDto>([], query.PageNumber, query.PageSize, 1));
        var users = new Mock<IApplicationUserService>();
        var userManager = CreateUserManager();
        userManager.Setup(item => item.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(employee);
        var controller = new DashboardController(requests.Object, users.Object, userManager.Object);
        SetControllerContext(controller, employee);

        var result = Assert.IsType<ViewResult>(await controller.Index(CancellationToken.None));
        var model = Assert.IsType<DashboardViewModel>(result.Model);

        Assert.False(model.IsAdministrator);
        Assert.Empty(model.PeopleByDepartment);
        requests.Verify(item => item.GetRequestCountsByCategoryAsync(It.IsAny<CancellationToken>()), Times.Never);
        requests.Verify(item => item.GetMonthlyRequestCountsAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        users.Verify(item => item.GetPeopleCountsByDepartmentAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static RequestsController CreateController(
        Mock<IServiceRequestService> requests,
        Mock<IRequestCategoryService> categories,
        Mock<UserManager<ApplicationUser>> userManager,
        ApplicationUser currentUser)
    {
        var controller = new RequestsController(requests.Object, categories.Object, userManager.Object);
        SetControllerContext(controller, currentUser);
        controller.TempData = new TempDataDictionary(
            controller.ControllerContext.HttpContext,
            Mock.Of<ITempDataProvider>());
        return controller;
    }

    private static Mock<UserManager<ApplicationUser>> CreateUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            store.Object,
            Options.Create(new IdentityOptions()),
            Mock.Of<IPasswordHasher<ApplicationUser>>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            new ServiceCollection().BuildServiceProvider(),
            Mock.Of<ILogger<UserManager<ApplicationUser>>>());
    }

    private static void SetControllerContext(Controller controller, ApplicationUser user, params string[] roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? user.Email ?? "test-user")
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "UnitTest"))
            }
        };
    }

    private static ApplicationUser CreateUser(bool isActive = true) => new(
        "Taylor",
        "Morgan",
        Guid.NewGuid(),
        "taylor@example.test")
    {
        Id = Guid.NewGuid(),
        UserName = "taylor@example.test",
        IsActive = isActive
    };

    private static ServiceRequest CreateRequest(Guid requesterId, Guid assignedToId)
    {
        var request = new ServiceRequest(
            "Service request",
            "A request used in controller access tests.",
            requesterId,
            Guid.NewGuid())
        {
            Id = Guid.NewGuid(),
            AssignedToId = assignedToId
        };
        return request;
    }
}
