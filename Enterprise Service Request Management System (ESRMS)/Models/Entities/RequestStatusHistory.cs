using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities
{
    public class RequestStatusHistory
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public Guid ServiceRequestId { get; private set; }

        public RequestStatus? PreviousStatus { get; private set; }

        public RequestStatus NewStatus { get; private set; }

        public Guid ChangedById { get; private set; }

        public string? Reason { get; private set; } = default!;

        public DateTime CreatedAt { get; private set; }

        // Navigation properties

        public ServiceRequest ServiceRequest { get; private set; }
            = null!;

        public ApplicationUser ChangedBy { get; private set; }
            = null!;

        // Required for EF Core
        private RequestStatusHistory()
        {
        }

        public RequestStatusHistory(
            Guid serviceRequestId,
            RequestStatus? previousStatus,
            RequestStatus newStatus,
            Guid changedById,
            string? reason = null)
        {
            if(serviceRequestId == Guid.Empty)
            {
                throw new DomainException($"Service request ID cannot be empty, {nameof(serviceRequestId)}");
            }
            if(changedById == Guid.Empty)
            {
                throw new DomainException($"Changed by ID cannot be empty, {nameof(changedById)}");
            }
            ServiceRequestId = serviceRequestId;
            PreviousStatus = previousStatus;
            NewStatus = newStatus;
            ChangedById = changedById;
            Reason = reason;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
