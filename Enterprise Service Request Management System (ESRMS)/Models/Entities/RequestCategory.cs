using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities
{
    public class RequestCategory
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ICollection<ServiceRequest> ServiceRequests { get; set; }
            = new List<ServiceRequest>();

        public RequestCategory(string name, string? description = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainException($"Request category name cannot be null or empty. {nameof(name)}");
            }
            Name = name;
            Description = description;
        }

        private RequestCategory()
        {
        }
    }
}
