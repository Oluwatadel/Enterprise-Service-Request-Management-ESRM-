using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Domain;

public sealed class ServiceRequestTests
{
    [Fact]
    public void Assign_SetsAssigneeAndAssignedStatus_WhenRequestIsOpen()
    {
        var officerId = Guid.NewGuid();
        var request = CreateRequest();

        request.Assign(officerId);

        Assert.Equal(officerId, request.AssignedToId);
        Assert.Equal(RequestStatus.Assigned, request.RequestStatus);
    }

    [Fact]
    public void Assign_RejectsEmptyOfficerId()
    {
        var request = CreateRequest();

        Assert.Throws<ArgumentException>(() => request.Assign(Guid.Empty));
    }

    [Fact]
    public void Assign_RejectsRequestThatIsNotOpen()
    {
        var request = CreateRequest();
        request.Assign(Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() => request.Assign(Guid.NewGuid()));
    }

    [Theory]
    [InlineData(RequestStatus.Assigned, RequestStatus.InProgress)]
    [InlineData(RequestStatus.Assigned, RequestStatus.Cancelled)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Completed)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Cancelled)]
    public void ChangeStatus_AllowsValidTransitions(RequestStatus initial, RequestStatus next)
    {
        var request = CreateRequest();
        if (initial == RequestStatus.Assigned)
        {
            request.Assign(Guid.NewGuid());
        }
        else
        {
            request.Assign(Guid.NewGuid());
            request.ChangeStatus(RequestStatus.InProgress);
        }

        request.ChangeStatus(next);

        Assert.Equal(next, request.RequestStatus);
        Assert.NotNull(request.UpdatedAt);
    }

    [Theory]
    [InlineData(RequestStatus.Open, RequestStatus.Completed)]
    [InlineData(RequestStatus.Completed, RequestStatus.InProgress)]
    [InlineData(RequestStatus.Cancelled, RequestStatus.Assigned)]
    public void ChangeStatus_RejectsInvalidTransitions(RequestStatus initial, RequestStatus next)
    {
        var request = CreateRequest();
        if (initial == RequestStatus.Assigned)
        {
            request.Assign(Guid.NewGuid());
        }
        else if (initial == RequestStatus.Completed)
        {
            request.Assign(Guid.NewGuid());
            request.ChangeStatus(RequestStatus.InProgress);
            request.ChangeStatus(RequestStatus.Completed);
        }
        else if (initial == RequestStatus.Cancelled)
        {
            request.Assign(Guid.NewGuid());
            request.ChangeStatus(RequestStatus.Cancelled);
        }

        Assert.Throws<Enterprise_Service_Request_Management_System__ESRMS_.Exceptions.DomainException>(
            () => request.ChangeStatus(next));
    }

    private static ServiceRequest CreateRequest() => new(
        "Network access",
        "Please restore network access to the library.",
        Guid.NewGuid(),
        Guid.NewGuid(),
        RequestPriority.Medium);
}
