using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Controllers;

public sealed class CategoriesController(IRequestCategoryService categoryService) : Controller
{
    [HttpGet]
    [HasPermission(Permissions.Administration.ManageCategories)]
    public async Task<IActionResult> Index(int pageNumber = 1, string? searchTerm = null)
    {
        var page = await categoryService.GetPagedAsync(new PagedQuery
        {
            PageNumber = Math.Max(pageNumber, 1),
            PageSize = 20,
            SearchTerm = searchTerm
        });

        return View(new CategoryListViewModel { Page = page, SearchTerm = searchTerm });
    }

    [HttpGet]
    [HasPermission(Permissions.Administration.ManageCategories)]
    public IActionResult Create() => View("Form", new CategoryFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Administration.ManageCategories)]
    public async Task<IActionResult> Create(CategoryFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var category = new RequestCategory(
            model.Name.Trim(),
            model.Description?.Trim())
        {
            IsActive = model.IsActive
        };

        await categoryService.CreateAsync(category, cancellationToken);
        TempData["Success"] = "Request category created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [HasPermission(Permissions.Administration.ManageCategories)]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        var category = await categoryService.GetByIdAsync(id, cancellationToken);
        return View("Form", new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Administration.ManageCategories)]
    public async Task<IActionResult> Edit(Guid id, CategoryFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var category = await categoryService.GetByIdAsync(id, cancellationToken);
        category.Name = model.Name.Trim();
        category.Description = model.Description?.Trim();
        category.IsActive = model.IsActive;

        await categoryService.UpdateAsync(id, category, cancellationToken);
        TempData["Success"] = "Request category updated.";
        return RedirectToAction(nameof(Index));
    }
}
