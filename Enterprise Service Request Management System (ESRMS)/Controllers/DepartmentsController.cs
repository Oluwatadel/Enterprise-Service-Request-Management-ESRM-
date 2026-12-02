using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Controllers;

public sealed class DepartmentsController(IDepartmentService departmentService) : Controller
{
    [HttpGet]
    [HasPermission(Permissions.Administration.ManageDepartments)]
    public async Task<IActionResult> Index(int pageNumber = 1, string? searchTerm = null)
    {
        var page = await departmentService.GetPagedAsync(new PagedQuery
        {
            PageNumber = Math.Max(pageNumber, 1),
            PageSize = 20,
            SearchTerm = searchTerm
        });

        return View(new DepartmentListViewModel { Page = page, SearchTerm = searchTerm });
    }

    [HttpGet]
    [HasPermission(Permissions.Administration.ManageDepartments)]
    public IActionResult Create() => View("Form", new DepartmentFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Administration.ManageDepartments)]
    public async Task<IActionResult> Create(DepartmentFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var department = new Department(model.Name.Trim(), model.Description?.Trim());
        await departmentService.CreateAsync(department, cancellationToken);
        TempData["Success"] = "Department created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [HasPermission(Permissions.Administration.ManageDepartments)]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        var department = await departmentService.GetByIdAsync(id, cancellationToken);
        return View("Form", new DepartmentFormViewModel
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Administration.ManageDepartments)]
    public async Task<IActionResult> Edit(Guid id, DepartmentFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var department = await departmentService.GetByIdAsync(id, cancellationToken);
        department.Name = model.Name.Trim();
        department.Description = model.Description?.Trim();
        await departmentService.UpdateAsync(id, department, cancellationToken);

        TempData["Success"] = "Department updated.";
        return RedirectToAction(nameof(Index));
    }
}
