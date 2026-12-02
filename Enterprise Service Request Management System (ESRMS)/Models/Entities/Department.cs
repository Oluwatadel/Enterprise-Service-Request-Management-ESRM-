using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using System.ComponentModel.DataAnnotations;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities
{
    public class Department
    {
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; } = default!;
        public string? Description { get; set; } = default!;
        public DateTime CreateDate { get; set; }
        public string? CreatedBy { get; set; } = default!;
        public ICollection<ApplicationUser> Users { get; set; } = [];

        public Department(string name, string? description = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainException("Department name is required.");
            }
            Id = Guid.NewGuid();
            Name = name.Trim();
            Description = description;
            CreateDate = DateTime.UtcNow;
        }
    }
}
