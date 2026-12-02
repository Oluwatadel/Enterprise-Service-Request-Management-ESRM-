namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;

public sealed record RequestCategoryDto(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
