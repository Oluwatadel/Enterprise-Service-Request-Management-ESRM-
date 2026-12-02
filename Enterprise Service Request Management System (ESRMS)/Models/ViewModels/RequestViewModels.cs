using System.ComponentModel.DataAnnotations;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;

public sealed class RequestListViewModel
{
    public PagedResult<ServiceRequestDto> Page { get; init; } = new([], 1, 20, 0);
    public string? SearchTerm { get; init; }
    public string? Status { get; init; }
    public string? Priority { get; init; }
    public Guid? CategoryId { get; init; }
    public IReadOnlyList<SelectListItem> Categories { get; init; } = [];
}

public sealed class RequestCreateViewModel
{
    [Required]
    [StringLength(100, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(4000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Request category")]
    public Guid? RequestCategoryId { get; set; }

    [Required]
    public RequestPriority? Priority { get; set; } = RequestPriority.Medium;

    public IReadOnlyList<SelectListItem> Categories { get; set; } = [];
}

public sealed class RequestDetailsViewModel
{
    public ServiceRequest Request { get; init; } = null!;
    public IReadOnlyList<SelectListItem> AssignableOfficers { get; init; } = [];
    public bool CanAssign { get; init; }
    public bool CanChangeStatus { get; init; }
    public bool CanComment { get; init; }
    public RequestStatusViewModel StatusChange { get; init; } = new();
    public RequestAssignViewModel Assignment { get; init; } = new();
}

public sealed class RequestStatusViewModel
{
    [Required]
    public RequestStatus? NewStatus { get; set; }

    [StringLength(500)]
    public string? Reason { get; set; }

    [StringLength(2000)]
    public string? Comment { get; set; }

    public IReadOnlyList<SelectListItem> StatusOptions { get; set; } = [];
}

public sealed class RequestAssignViewModel
{
    [Required]
    [Display(Name = "Support officer")]
    public Guid? OfficerId { get; set; }

    [StringLength(2000)]
    public string? Comment { get; set; }
}
