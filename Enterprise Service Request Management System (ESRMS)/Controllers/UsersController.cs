using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Controllers;

public sealed class UsersController(
    IApplicationUserService userService,
    IDepartmentService departmentService,
    IApplicationRoleService roleService,
    IUserRoleService userRoleService,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    [HasPermission(Permissions.Administration.ManageUsers)]
    public async Task<IActionResult> Index(int pageNumber = 1, string? searchTerm = null)
    {
        var page = await userService.GetPagedAsync(new PagedQuery
        {
            PageNumber = Math.Max(pageNumber, 1),
            PageSize = 20,
            SearchTerm = searchTerm
        });

        var departments = await departmentService.GetPagedAsync(new PagedQuery { PageSize = 100 });
        var departmentNames = departments.Items.ToDictionary(department => department.Id, department => department.Name);
        var rolesByUser = new Dictionary<Guid, string[]>();

        foreach (var userDto in page.Items)
        {
            var user = await userManager.FindByIdAsync(userDto.Id.ToString());
            if (user is not null)
            {
                var userRoles = await userManager.GetRolesAsync(user);
                rolesByUser[userDto.Id] = userRoles.ToArray();
            }
        }

        return View(new UserListViewModel
        {
            Page = page,
            SearchTerm = searchTerm,
            DepartmentNames = departmentNames,
            UserRoles = rolesByUser
        });
    }

    [HttpGet]
    [HasPermission(Permissions.Administration.ManageUsers)]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        return View(await PopulateOptionsAsync(new UserCreateViewModel(), cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Administration.ManageUsers)]
    public async Task<IActionResult> Create(UserCreateViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(await PopulateOptionsAsync(model, cancellationToken));
        }

        try
        {
            var department = await departmentService.GetByIdAsync(model.DepartmentId!.Value, cancellationToken);
            await roleService.GetByNameAsync(model.RoleName, cancellationToken);

            var user = new ApplicationUser(
                model.FirstName.Trim(),
                model.LastName.Trim(),
                department.Id,
                model.Email.Trim())
            {
                UserName = model.Email.Trim()
            };

            var createResult = await userManager.CreateAsync(user, model.TemporaryPassword);
            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(await PopulateOptionsAsync(model, cancellationToken));
            }

            await userRoleService.AddUserToRoleAsync(user.Id, model.RoleName, cancellationToken);
            TempData["Success"] = $"Account created for {user.FirstName} {user.LastName}.";
            return RedirectToAction(nameof(Index));
        }
        catch (NotFoundException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }
        catch (DomainException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }

        return View(await PopulateOptionsAsync(model, cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Administration.ManageUsers)]
    public async Task<IActionResult> ToggleActive(Guid id, CancellationToken cancellationToken)
    {
        if (Guid.TryParse(userManager.GetUserId(User), out var currentUserId) && currentUserId == id)
        {
            TempData["Error"] = "You cannot deactivate your own account.";
            return RedirectToAction(nameof(Index));
        }

        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null)
        {
            return NotFound();
        }

        user.IsActive = !user.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            TempData["Error"] = string.Join("; ", result.Errors.Select(error => error.Description));
        }
        else
        {
            TempData["Success"] = user.IsActive ? "Account activated." : "Account deactivated.";
        }

        cancellationToken.ThrowIfCancellationRequested();
        return RedirectToAction(nameof(Index));
    }

    private async Task<UserCreateViewModel> PopulateOptionsAsync(
        UserCreateViewModel model,
        CancellationToken cancellationToken)
    {
        var departments = await departmentService.GetPagedAsync(
            new PagedQuery { PageSize = 100 }, cancellationToken);
        var roles = await roleService.GetPagedAsync(new PagedQuery { PageSize = 100 }, cancellationToken);

        model.Departments = departments.Items
            .Select(department => new SelectListItem(department.Name, department.Id.ToString()))
            .ToArray();
        model.Roles = roles.Items
            .Select(role => new SelectListItem(role.Name, role.Name))
            .ToArray();

        return model;
    }
}
