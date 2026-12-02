namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;

public sealed record RequestCommentDto(
    Guid Id,
    Guid ServiceRequestId,
    Guid CreatedById,
    string Comment,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
