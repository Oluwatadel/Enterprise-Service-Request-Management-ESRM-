using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string EmployeeNumber { get; set; } = string.Empty;

        public Guid DepartmentId { get; set; }

        public Department Department { get; set; } = null!;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<ServiceRequest> CreatedRequests { get; set; } = [];

        public ICollection<ServiceRequest> AssignedRequests { get; set; } = [];

        public ApplicationUser(string firstName, string lastName, Guid departmentId, string email)
        {
            if(string.IsNullOrWhiteSpace(firstName))
            {
                throw new DomainException($"First name cannot be null or empty. {nameof(firstName)}");
            }

            if(string.IsNullOrWhiteSpace(lastName))
            {
                throw new DomainException($"Last name cannot be null or empty. {nameof(lastName)}");
            }

            if(departmentId == Guid.Empty)
            {
                throw new DomainException($"Department ID cannot be empty. {nameof(departmentId)}");
            }
            if(string.IsNullOrWhiteSpace(email))
            {
                throw new DomainException($"Email cannot be null or empty. {nameof(email)}");
            }
            
            FirstName = firstName;
            LastName = lastName;
            DepartmentId = departmentId;
            GenerateEmployeeNumber();
            Email = email;
        }

        private ApplicationUser()
        {
        }

        private void GenerateEmployeeNumber()
        {
            // Generate a unique employee number based on your logic
            // For example, you can use a combination of timestamp and random number
            var nameTag = $"{FirstName.Substring(0, 1).ToUpper()}{LastName.Substring(0, 1).ToUpper()}";
            EmployeeNumber = $"EMP-{nameTag}-{DateTime.UtcNow.Ticks}-{new Random().Next(1000, 9999)}";
        }

    }
}
