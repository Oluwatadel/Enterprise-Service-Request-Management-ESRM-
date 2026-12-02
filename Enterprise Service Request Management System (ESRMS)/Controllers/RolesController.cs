using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Controllers;

public sealed class RolesController(IApplicationRoleService roleService) : Controller
{
    private static readonly string[] PermissionValues =
    [
        Permissions.Requests.Read,
        Permissions.Requests.Create,
        Permissions.Requests.Assign,
        Permissions.Requests.ChangeStatus,
        Permissions.Requests.Comment,
        Permissions.Administration.ManageUsers,
        Permissions.Administration.ManageRoles,
        Permissions.Administration.ManageDepartments,
        Permissions.Administration.ManageCategories
    ];

    [HttpGet]
    [HasPermission(Permissions.Administration.ManageRoles)]
    public async Task<IActionResult> Index(int pageNumber = 1, string? searchTerm = null)
    {
        var page = await roleService.GetPagedAsync(new PagedQuery
        {
            PageNumber = Math.Max(pageNumber, 1),
            PageSize = 20,
            SearchTerm = searchTerm
        });

        return View(new RoleListViewModel { Page = page, SearchTerm = searchTerm });
    }

    [HttpGet]
    [HasPermission(Permissions.Administration.ManageRoles)]
    public IActionResult Create() => View("Form", PopulatePermissions(new RoleFormViewModel()));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Administration.ManageRoles)]
    public async Task<IActionResult> Create(RoleFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", PopulatePermissions(model));
        }

        var role = new ApplicationRole(model.Name.Trim(), model.Description?.Trim());
        try
        {
            await roleService.CreateAsync(role, cancellationToken);
            foreach (var permission in model.Permissions.Distinct(StringComparer.Ordinal))
            {
                if (PermissionValues.Contains(permission, StringComparer.Ordinal))
                {
                    await roleService.AddPermissionAsync(role.Name!, permission, cancellationToken);
                }
            }
        }
        catch (Exception exception) when (exception is InvalidOperationException or Exceptions.DomainException)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View("Form", PopulatePermissions(model));
        }

        TempData["Success"] = "Role created with the selected permissions.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [HasPermission(Permissions.Administration.ManageRoles)]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        var role = await roleService.GetByIdAsync(id, cancellationToken);
        var permissions = await roleService.GetPermissionsAsync(role.Name!, cancellationToken);
        return View("Form", PopulatePermissions(new RoleFormViewModel
        {
            Id = role.Id,
            Name = role.Name ?? string.Empty,
            Description = role.Description,
            Permissions = permissions.ToList()
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Administration.ManageRoles)]
    public async Task<IActionResult> Edit(Guid id, RoleFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", PopulatePermissions(model));
        }

        try
        {
            var role = await roleService.GetByIdAsync(id, cancellationToken);
            role.Name = model.Name.Trim();
            role.Description = model.Description?.Trim();
            await roleService.UpdateAsync(id, role, cancellationToken);

            var currentPermissions = await roleService.GetPermissionsAsync(role.Name!, cancellationToken);
            var selectedPermissions = model.Permissions
                .Where(permission => PermissionValues.Contains(permission, StringComparer.Ordinal))
                .Distinct(StringComparer.Ordinal)
                .ToHashSet(StringComparer.Ordinal);

            foreach (var permission in currentPermissions.Where(permission => !selectedPermissions.Contains(permission)))
            {
                await roleService.RemovePermissionAsync(role.Name!, permission, cancellationToken);
            }

            foreach (var permission in selectedPermissions.Except(currentPermissions, StringComparer.Ordinal))
            {
                await roleService.AddPermissionAsync(role.Name!, permission, cancellationToken);
            }
        }
        catch (Exception exception) when (exception is InvalidOperationException or Exceptions.DomainException)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View("Form", PopulatePermissions(model));
        }

        TempData["Success"] = "Role and permissions updated.";
        return RedirectToAction(nameof(Index));
    }

    private static RoleFormViewModel PopulatePermissions(RoleFormViewModel model)
    {
        model.AvailablePermissions = PermissionValues
            .Select(permission => new SelectListItem(
                permission,
                permission,
                model.Permissions.Contains(permission, StringComparer.Ordinal)))
            .ToArray();

        return model;
    }
}
