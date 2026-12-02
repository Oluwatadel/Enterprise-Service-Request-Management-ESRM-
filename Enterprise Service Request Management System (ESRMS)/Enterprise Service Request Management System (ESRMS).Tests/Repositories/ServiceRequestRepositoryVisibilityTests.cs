using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Repositories;

public sealed class ServiceRequestRepositoryVisibilityTests
{
    [Fact]
    public async Task GetPagedAsync_ReturnsRequestsCreatedByOrAssignedToViewer()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var department = new Department("Research");
        var requester = CreateUser("requester", department.Id);
        var assignee = CreateUser("assignee", department.Id);
        var otherUser = CreateUser("other", department.Id);
        var category = new RequestCategory("Facilities");

        db.Departments.Add(department);
        db.Users.AddRange(requester, assignee, otherUser);
        db.RequestCategories.Add(category);
        db.ServiceRequests.AddRange(
            new ServiceRequest("Requester own request", "Created by viewer", requester.Id, category.Id),
            new ServiceRequest("Assigned request", "Assigned to viewer", otherUser.Id, assignee.Id, category.Id),
            new ServiceRequest("Unrelated request", "Created by another user", otherUser.Id, category.Id));
        await db.SaveChangesAsync();

        var repository = new ServiceRequestRepository(db);

        var requesterPage = await repository.GetPagedAsync(new PagedQuery
        {
            AccessibleToUserId = requester.Id
        });
        var assigneePage = await repository.GetPagedAsync(new PagedQuery
        {
            AccessibleToUserId = assignee.Id
        });

        Assert.Equal(1, requesterPage.TotalCount);
        Assert.Equal("Requester own request", Assert.Single(requesterPage.Items).Title);
        Assert.Equal(1, assigneePage.TotalCount);
        Assert.Equal("Assigned request", Assert.Single(assigneePage.Items).Title);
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
