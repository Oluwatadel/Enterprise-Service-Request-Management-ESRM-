using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }

        public ApplicationRole(
           string name,
           string? description = null)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new DomainException("Role name is required.");
                }

                Id = Guid.NewGuid();
                Name = name.Trim();
                Description = description;
                CreatedAt = DateTime.UtcNow;
        }
    }
}