using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Services;

public sealed class ServiceRequestWorkflowCommentTests
{
    [Fact]
    public async Task AssignAsync_SavesAssignmentAndOptionalCommentTogether()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var department = new Department("Operations");
        var requester = CreateUser("requester", department.Id);
        var assignee = CreateUser("assignee", department.Id);
        var administrator = CreateUser("administrator", department.Id);
        var category = new RequestCategory("Equipment");
        var request = new ServiceRequest(
            "Laptop setup",
            "Prepare a laptop for a new staff member.",
            requester.Id,
            category.Id);
        request.CreatedBy = requester;
        request.RequestCategory = category;

        db.Departments.Add(department);
        db.Users.AddRange(requester, assignee, administrator);
        db.RequestCategories.Add(category);
        await db.SaveChangesAsync();

        db.ServiceRequests.Add(request);
        await db.SaveChangesAsync();

        var requestRepository = new ServiceRequestRepository(db);
        var userRepository = new ApplicationUserRepository(db);
        var historyRepository = new RequestStatusHistoryRepository(db);
        var commentRepository = new RequestCommentRepository(db);
        var service = new ServiceRequestService(
            requestRepository,
            userRepository,
            historyRepository,
            commentRepository);

        await service.AssignAsync(
            request.Id,
            assignee.Id,
            administrator.Id,
            "The device is needed before Monday.");

        db.ChangeTracker.Clear();
        var savedRequest = await requestRepository.GetWithDetailsAsync(request.Id);

        Assert.NotNull(savedRequest);
        Assert.Equal(RequestStatus.Assigned, savedRequest.RequestStatus);
        Assert.Equal(assignee.Id, savedRequest.AssignedToId);
        var savedComment = Assert.Single(savedRequest.Comments);
        Assert.Equal("The device is needed before Monday.", savedComment.Comment);
        Assert.Equal(administrator.Id, savedComment.CreatedById);
    }

    private static ApplicationUser CreateUser(string name, Guid departmentId)
    {
        var email = $"{name}@example.test";

        return new ApplicationUser(name, "User", departmentId, email)
        {
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            NormalizedEmail = email.ToUpperInvariant(),
            PasswordHash = "test-password-hash"
        };
    }
}
