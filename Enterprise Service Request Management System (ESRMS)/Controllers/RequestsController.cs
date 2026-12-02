using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Constants;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Controllers;

[Authorize]
public sealed class RequestsController(
    IServiceRequestService requestService,
    IRequestCategoryService categoryService,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    [HasPermission(Permissions.Requests.Read)]
    public async Task<IActionResult> Index(
        int pageNumber = 1,
        string? searchTerm = null,
        string? status = null,
        string? priority = null,
        Guid? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
        {
            return Challenge();
        }

        var query = BuildScopedQuery(currentUser, pageNumber, searchTerm, status, priority, categoryId);
        var page = await requestService.GetPagedAsync(query, cancellationToken);
        var categoriesPage = await categoryService.GetPagedAsync(
            new PagedQuery { PageSize = 100, IsActive = true }, cancellationToken);

        var model = new RequestListViewModel
        {
            Page = page,
            SearchTerm = searchTerm,
            Status = status,
            Priority = priority,
            CategoryId = categoryId,
            Categories = categoriesPage.Items.Select(category => new SelectListItem(
                category.Name,
                category.Id.ToString(),
                category.Id == categoryId)).ToArray()
        };

        return View(model);
    }

    [HttpGet]
    [HasPermission(Permissions.Requests.Create)]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new RequestCreateViewModel();
        await PopulateCategoriesAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Requests.Create)]
    public async Task<IActionResult> Create(RequestCreateViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model, cancellationToken);
            return View(model);
        }

        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
        {
            return Challenge();
        }

        var category = await categoryService.GetByIdAsync(model.RequestCategoryId!.Value, cancellationToken);
        if (!category.IsActive)
        {
            ModelState.AddModelError(nameof(model.RequestCategoryId), "Choose an active request category.");
            await PopulateCategoriesAsync(model, cancellationToken);
            return View(model);
        }

        var request = new ServiceRequest(
            model.Title.Trim(),
            model.Description.Trim(),
            currentUser.Id,
            category.Id,
            model.Priority!.Value);

        await requestService.CreateAsync(request, cancellationToken);
        TempData["Success"] = "Your service request has been submitted.";
        return RedirectToAction(nameof(Details), new { id = request.Id });
    }

    [HttpGet]
    [HasPermission(Permissions.Requests.Read)]
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        var request = await requestService.GetWithDetailsAsync(id, cancellationToken);
        if (!await CanViewRequestAsync(request))
        {
            return Forbid();
        }

        var officers = await GetSupportOfficersAsync();
        return View(new RequestDetailsViewModel
        {
            Request = request,
            AssignableOfficers = officers,
            CanAssign = User.HasClaim(Permissions.ClaimType, Permissions.Requests.Assign) && request.RequestStatus == RequestStatus.Open,
            CanChangeStatus = User.HasClaim(Permissions.ClaimType, Permissions.Requests.ChangeStatus),
            CanComment = User.HasClaim(Permissions.ClaimType, Permissions.Requests.Comment),
            StatusChange = new RequestStatusViewModel
            {
                StatusOptions = GetStatusOptions(request.RequestStatus)
            }
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Requests.Assign)]
    public async Task<IActionResult> Assign(
        Guid id,
        [Bind(Prefix = "Assignment")] RequestAssignViewModel model,
        CancellationToken cancellationToken)
    {
        var request = await requestService.GetWithDetailsAsync(id, cancellationToken);
        if (!await CanViewRequestAsync(request))
        {
            return Forbid();
        }

        if (!ModelState.IsValid || model.OfficerId is null)
        {
            TempData["Error"] = "Choose a support officer.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var officer = await userManager.FindByIdAsync(model.OfficerId.Value.ToString());
        if (officer is null || !officer.IsActive || !await userManager.IsInRoleAsync(officer, RoleNames.SupportOfficer))
        {
            TempData["Error"] = "Choose an active support officer.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
        {
            return Challenge();
        }

        try
        {
            await requestService.AssignAsync(
                id,
                officer.Id,
                currentUser.Id,
                model.Comment,
                cancellationToken);
            TempData["Success"] = "The request has been assigned.";
        }
        catch (DomainException exception)
        {
            TempData["Error"] = exception.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Requests.ChangeStatus)]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [Bind(Prefix = "StatusChange")] RequestStatusViewModel model,
        CancellationToken cancellationToken)
    {
        var request = await requestService.GetWithDetailsAsync(id, cancellationToken);
        if (!await CanViewRequestAsync(request))
        {
            return Forbid();
        }

        if (!ModelState.IsValid || model.NewStatus is null)
        {
            TempData["Error"] = "Choose a valid status.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
        {
            return Challenge();
        }

        try
        {
            await requestService.ChangeStatusAsync(
                id,
                model.NewStatus.Value,
                currentUser.Id,
                model.Reason,
                model.Comment,
                cancellationToken);
            TempData["Success"] = "The request status has been updated.";
        }
        catch (DomainException exception)
        {
            TempData["Error"] = exception.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        return await userManager.GetUserAsync(User);
    }

    private PagedQuery BuildScopedQuery(
        ApplicationUser currentUser,
        int pageNumber,
        string? searchTerm,
        string? status,
        string? priority,
        Guid? categoryId)
    {
        var query = new PagedQuery
        {
            PageNumber = Math.Max(1, pageNumber),
            PageSize = 20,
            SearchTerm = searchTerm,
            Status = status,
            Priority = priority,
            CategoryId = categoryId
        };

        if (User.IsInRole(RoleNames.Administrator))
        {
            return query;
        }

        return new PagedQuery
        {
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            SearchTerm = query.SearchTerm,
            Status = query.Status,
            Priority = query.Priority,
            CategoryId = query.CategoryId,
            AccessibleToUserId = currentUser.Id
        };
    }

    private async Task<bool> CanViewRequestAsync(ServiceRequest request)
    {
        if (User.IsInRole(RoleNames.Administrator))
        {
            return true;
        }

        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
        {
            return false;
        }

        return request.CreatedById == currentUser.Id || request.AssignedToId == currentUser.Id;
    }

    private async Task<IReadOnlyList<SelectListItem>> GetSupportOfficersAsync()
    {
        var officers = await userManager.GetUsersInRoleAsync(RoleNames.SupportOfficer);
        return officers
            .Where(officer => officer.IsActive)
            .OrderBy(officer => officer.LastName)
            .ThenBy(officer => officer.FirstName)
            .Select(officer => new SelectListItem(
                $"{officer.FirstName} {officer.LastName}",
                officer.Id.ToString()))
            .ToArray();
    }

    private static IReadOnlyList<SelectListItem> GetStatusOptions(RequestStatus currentStatus)
    {
        var statuses = currentStatus switch
        {
            RequestStatus.Assigned => new[] { RequestStatus.InProgress, RequestStatus.Cancelled },
            RequestStatus.InProgress => new[] { RequestStatus.Completed, RequestStatus.Cancelled },
            _ => []
        };

        return statuses
            .Select(status => new SelectListItem(status.ToString(), status.ToString()))
            .ToArray();
    }

    private async Task PopulateCategoriesAsync(RequestCreateViewModel model, CancellationToken cancellationToken)
    {
        var categories = await categoryService.GetPagedAsync(
            new PagedQuery { PageSize = 100, IsActive = true }, cancellationToken);
        model.Categories = categories.Items
            .Select(category => new SelectListItem(category.Name, category.Id.ToString()))
            .ToArray();
    }
}
