namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;

public sealed record ApplicationUserDto(
    Guid Id,
    string FirstName,
    string LastName,
    string EmployeeNumber,
    string? Email,
    Guid DepartmentId,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
