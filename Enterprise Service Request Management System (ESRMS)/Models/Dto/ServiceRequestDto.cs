using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;

public sealed record ServiceRequestDto(
    Guid Id,
    string Title,
    string Description,
    Guid CreatedById,
    Guid? AssignedToId,
    Guid RequestCategoryId,
    RequestStatus RequestStatus,
    RequestPriority RequestPriority,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
