using System.ComponentModel.DataAnnotations;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;

public sealed class CategoryListViewModel
{
    public PagedResult<RequestCategoryDto> Page { get; init; } = new([], 1, 20, 0);
    public string? SearchTerm { get; init; }
}

public sealed class CategoryFormViewModel
{
    public Guid? Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed class DepartmentListViewModel
{
    public PagedResult<DepartmentDto> Page { get; init; } = new([], 1, 20, 0);
    public string? SearchTerm { get; init; }
}

public sealed class DepartmentFormViewModel
{
    public Guid? Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}

public sealed class UserListViewModel
{
    public PagedResult<ApplicationUserDto> Page { get; init; } = new([], 1, 20, 0);
    public string? SearchTerm { get; init; }
    public IReadOnlyDictionary<Guid, string> DepartmentNames { get; init; } = new Dictionary<Guid, string>();
    public IReadOnlyDictionary<Guid, string[]> UserRoles { get; init; } = new Dictionary<Guid, string[]>();
}

public sealed class UserCreateViewModel
{
    [Required]
    [StringLength(100)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8)]
    public string TemporaryPassword { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Department")]
    public Guid? DepartmentId { get; set; }

    [Required]
    [Display(Name = "Initial role")]
    public string RoleName { get; set; } = string.Empty;

    public IReadOnlyList<SelectListItem> Departments { get; set; } = [];
    public IReadOnlyList<SelectListItem> Roles { get; set; } = [];
}

public sealed class RoleListViewModel
{
    public PagedResult<ApplicationRoleDto> Page { get; init; } = new([], 1, 20, 0);
    public string? SearchTerm { get; init; }
}

public sealed class RoleFormViewModel
{
    public Guid? Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Role name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public List<string> Permissions { get; set; } = [];
    public IReadOnlyList<SelectListItem> AvailablePermissions { get; set; } = [];
}
