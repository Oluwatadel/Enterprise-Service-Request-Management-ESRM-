using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using System.ComponentModel.DataAnnotations;
using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using System.Net.NetworkInformation;
using System.Security.Cryptography;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities
{
    public class ServiceRequest
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // User who submitted the request
        public Guid CreatedById { get; set; }

        public ApplicationUser CreatedBy { get; set; } = null!;

        // Support officer assigned to the request
        public Guid? AssignedToId { get; set; } = default!;

        public ApplicationUser? AssignedTo { get; set; } = default!;
        public Guid RequestCategoryId { get; set; }

        public RequestCategory? RequestCategory { get; set; } = default!;

        public RequestStatus RequestStatus { get; set; } = RequestStatus.Open;

        public RequestPriority RequestPriority { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public ICollection<RequestComment> Comments { get; private set; } = [];
        public ICollection<RequestStatusHistory> StatusHistories { get; private set; } = [];

        private ServiceRequest()
        {
        }

        public ServiceRequest(
            string title,
            string description,
            Guid createdById,
            Guid assignedToId,
            Guid requestCategoryId,
            RequestPriority requestPriority = RequestPriority.Medium)
        {
            Title = title;
            Description = description;
            CreatedById = createdById;
            AssignedToId = assignedToId;
            RequestCategoryId = requestCategoryId;

            RequestPriority = requestPriority;
        }

        public ServiceRequest(
            string title,
            string description,
            Guid createdById,
            Guid requestCategoryId,
            RequestPriority requestPriority = RequestPriority.Medium)
        {
            Title = title;
            Description = description;
            CreatedById = createdById;
            RequestCategoryId = requestCategoryId;
            RequestPriority = requestPriority;
            RequestStatus = RequestStatus.Open;
        }


        public void AddComment(RequestComment comment)
        {
            Comments.Add(comment);
        }

        public void AddStatusHistory(RequestStatusHistory statusHistory)
        {
            StatusHistories.Add(statusHistory);
        }

        public void Assign(Guid officerId)
        {
            if (RequestStatus != RequestStatus.Open)
            {
                throw new InvalidOperationException(
                    "Only open requests can be assigned.");
            }

            if (officerId == Guid.Empty)
                throw new ArgumentException("Officer is required.");

            AssignedToId = officerId;
            RequestStatus = RequestStatus.Assigned;
        }

        public void ChangeStatus(RequestStatus newStatus)
        {
            var isValidTransition = RequestStatus switch
            {
                RequestStatus.Assigned => newStatus is RequestStatus.InProgress or RequestStatus.Cancelled,
                RequestStatus.InProgress => newStatus is RequestStatus.Completed or RequestStatus.Cancelled,
                _ => false
            };

            if (!isValidTransition)
            {
                throw new DomainException($"A request cannot move from {RequestStatus} to {newStatus}.");
            }

            RequestStatus = newStatus;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
