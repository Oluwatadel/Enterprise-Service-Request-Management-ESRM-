using System.Text.RegularExpressions;
using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Domain;

public sealed class EntityValidationTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void ApplicationUser_RejectsMissingFirstName(string? firstName)
    {
        Assert.Throws<DomainException>(() => new ApplicationUser(
            firstName!, "Morgan", Guid.NewGuid(), "morgan@example.test"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void ApplicationUser_RejectsMissingLastName(string? lastName)
    {
        Assert.Throws<DomainException>(() => new ApplicationUser(
            "Taylor", lastName!, Guid.NewGuid(), "taylor@example.test"));
    }

    [Fact]
    public void ApplicationUser_RejectsEmptyDepartmentId()
    {
        Assert.Throws<DomainException>(() => new ApplicationUser(
            "Taylor", "Morgan", Guid.Empty, "taylor@example.test"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void ApplicationUser_RejectsMissingEmail(string? email)
    {
        Assert.Throws<DomainException>(() => new ApplicationUser(
            "Taylor", "Morgan", Guid.NewGuid(), email!));
    }

    [Fact]
    public void ApplicationUser_CreatesEmployeeNumberFromInitials()
    {
        var user = new ApplicationUser("taylor", "morgan", Guid.NewGuid(), "taylor@example.test");

        Assert.Matches(new Regex("^EMP-TM-[0-9]+-[0-9]{4}$"), user.EmployeeNumber);
        Assert.True(user.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Department_RejectsMissingName(string? name)
    {
        Assert.Throws<DomainException>(() => new Department(name!));
    }

    [Fact]
    public void Department_TrimsNameAndCreatesIdentifier()
    {
        var department = new Department("  Research  ");

        Assert.Equal("Research", department.Name);
        Assert.NotEqual(Guid.Empty, department.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void ApplicationRole_RejectsMissingName(string? name)
    {
        Assert.Throws<DomainException>(() => new ApplicationRole(name!));
    }

    [Fact]
    public void ApplicationRole_TrimsName()
    {
        var role = new ApplicationRole("  SupportOfficer  ");

        Assert.Equal("SupportOfficer", role.Name);
        Assert.NotEqual(Guid.Empty, role.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void RequestCategory_RejectsMissingName(string? name)
    {
        Assert.Throws<DomainException>(() => new RequestCategory(name!));
    }

    [Fact]
    public void RequestCategory_DefaultsToActive()
    {
        var category = new RequestCategory("Facilities");

        Assert.True(category.IsActive);
        Assert.Equal("Facilities", category.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void RequestComment_RejectsMissingComment(string? comment)
    {
        Assert.Throws<DomainException>(() => new RequestComment(comment!, Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public void RequestComment_RetainsRequestAndAuthorIds()
    {
        var requestId = Guid.NewGuid();
        var authorId = Guid.NewGuid();
        var comment = new RequestComment("Please check the network cable.", requestId, authorId);

        Assert.Equal(requestId, comment.ServiceRequestId);
        Assert.Equal(authorId, comment.CreatedById);
    }

    [Fact]
    public void RequestStatusHistory_RejectsEmptyRequestId()
    {
        Assert.Throws<DomainException>(() => new RequestStatusHistory(
            Guid.Empty, RequestStatus.Open, RequestStatus.Assigned, Guid.NewGuid()));
    }

    [Fact]
    public void RequestStatusHistory_RejectsEmptyChangedById()
    {
        Assert.Throws<DomainException>(() => new RequestStatusHistory(
            Guid.NewGuid(), RequestStatus.Open, RequestStatus.Assigned, Guid.Empty));
    }

    [Fact]
    public void RequestStatusHistory_RecordsStatusesActorAndReason()
    {
        var requestId = Guid.NewGuid();
        var changedById = Guid.NewGuid();
        var history = new RequestStatusHistory(
            requestId,
            RequestStatus.Open,
            RequestStatus.Assigned,
            changedById,
            "Assigned to the support team.");

        Assert.Equal(requestId, history.ServiceRequestId);
        Assert.Equal(RequestStatus.Open, history.PreviousStatus);
        Assert.Equal(RequestStatus.Assigned, history.NewStatus);
        Assert.Equal(changedById, history.ChangedById);
        Assert.Equal("Assigned to the support team.", history.Reason);
    }
}
