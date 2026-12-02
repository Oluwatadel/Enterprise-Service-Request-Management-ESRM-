using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities
{
    public class RequestComment
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ServiceRequestId { get; set; }

        public Guid CreatedById { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties

        public ServiceRequest ServiceRequest { get; set; } = null!;

        public ApplicationUser CreatedBy { get; set; } = null!;

        public RequestComment(string comment, Guid serviceRequestId, Guid createdById)
        {
            if (string.IsNullOrWhiteSpace(comment))
            {
                throw new DomainException($"Comment cannot be null or empty, {nameof(comment)}");
            }
            Comment = comment;
            ServiceRequestId = serviceRequestId;
            CreatedById = createdById;
        }

        private RequestComment()
        {
        }
    }
}
