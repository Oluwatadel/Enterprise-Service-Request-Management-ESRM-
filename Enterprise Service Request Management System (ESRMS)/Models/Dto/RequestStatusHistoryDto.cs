using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;

public sealed record RequestStatusHistoryDto(
    Guid Id,
    Guid ServiceRequestId,
    RequestStatus? PreviousStatus,
    RequestStatus NewStatus,
    Guid ChangedById,
    string? Reason,
    DateTime CreatedAt);
