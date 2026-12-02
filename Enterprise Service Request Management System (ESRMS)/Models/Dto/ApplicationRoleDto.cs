namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;

public sealed record ApplicationRoleDto(
    Guid Id,
    string? Name,
    string? Description,
    DateTime CreatedAt,
    DateTime UpdatedAt);
