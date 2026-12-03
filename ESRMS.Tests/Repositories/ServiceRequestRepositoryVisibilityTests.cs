using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Repositories;

public sealed class ServiceRequestRepositoryVisibilityTests
{
    [Fact]
    public async Task GetPagedAsync_AppliesSearchStatusPriorityCategoryAndDepartmentFilters()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var engineering = new Department("Engineering");
        var finance = new Department("Finance");
        var requester = CreateUser("requester", engineering.Id);
        var assignedOfficer = CreateUser("officer", engineering.Id);
        var otherRequester = CreateUser("other", finance.Id);
        var network = new RequestCategory("Network");
        var facilities = new RequestCategory("Facilities");
        var matchingRequest = new ServiceRequest(
            "VPN access issue",
            "Cannot connect to the engineering VPN.",
            requester.Id,
            network.Id,
            RequestPriority.High)
        {
            CreatedBy = requester,
            RequestCategory = network
        };
        matchingRequest.Assign(assignedOfficer.Id);
        var unrelatedRequest = new ServiceRequest(
            "Office chair",
            "Chair needs repair.",
            otherRequester.Id,
            facilities.Id,
            RequestPriority.Low)
        {
            CreatedBy = otherRequester,
            RequestCategory = facilities
        };

        db.Departments.AddRange(engineering, finance);
        db.Users.AddRange(requester, assignedOfficer, otherRequester);
        db.RequestCategories.AddRange(network, facilities);
        db.ServiceRequests.AddRange(matchingRequest, unrelatedRequest);
        await db.SaveChangesAsync();

        var repository = new ServiceRequestRepository(db);
        var result = await repository.GetPagedAsync(new PagedQuery
        {
            SearchTerm = "VPN",
            Status = "Assigned",
            Priority = "High",
            CategoryId = network.Id,
            DepartmentId = engineering.Id,
            PageSize = 10
        });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(matchingRequest.Id, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task GetPagedAsync_SortsAndPagesMatchingRequests()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var department = new Department("Support");
        var user = CreateUser("requester", department.Id);
        var category = new RequestCategory("Network");
        db.Departments.Add(department);
        db.Users.Add(user);
        db.RequestCategories.Add(category);
        db.ServiceRequests.AddRange(
            CreateRequest("Alpha", user, category, new DateTime(2025, 1, 1)),
            CreateRequest("Beta", user, category, new DateTime(2025, 1, 2)),
            CreateRequest("Gamma", user, category, new DateTime(2025, 1, 3)));
        await db.SaveChangesAsync();

        var result = await new ServiceRequestRepository(db).GetPagedAsync(new PagedQuery
        {
            SortBy = "Title",
            PageNumber = 2,
            PageSize = 1
        });

        Assert.Equal(3, result.TotalCount);
        Assert.Equal("Beta", Assert.Single(result.Items).Title);
    }

    [Theory]
    [InlineData("Unknown", null)]
    [InlineData(null, "Urgent")]
    public async Task GetPagedAsync_RejectsUnknownStatusAndPriority(string? status, string? priority)
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();
        var repository = new ServiceRequestRepository(db);

        await Assert.ThrowsAsync<ArgumentException>(() => repository.GetPagedAsync(new PagedQuery
        {
            Status = status,
            Priority = priority
        }));
    }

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
            Id = Guid.NewGuid(),
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            NormalizedEmail = email.ToUpperInvariant(),
            PasswordHash = "test-password-hash"
        };
    }

    private static ServiceRequest CreateRequest(
        string title,
        ApplicationUser requester,
        RequestCategory category,
        DateTime createdAt)
    {
        return new ServiceRequest(title, "Request description", requester.Id, category.Id)
        {
            CreatedBy = requester,
            RequestCategory = category,
            CreatedAt = createdAt
        };
    }
}
