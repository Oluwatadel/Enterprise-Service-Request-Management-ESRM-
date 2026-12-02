namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;

public sealed record DepartmentDto(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreateDate,
    string? CreatedBy);
