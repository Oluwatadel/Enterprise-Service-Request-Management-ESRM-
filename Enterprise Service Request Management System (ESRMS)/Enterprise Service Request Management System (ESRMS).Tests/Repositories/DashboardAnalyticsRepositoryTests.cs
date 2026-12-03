using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Repositories;

public sealed class DashboardAnalyticsRepositoryTests
{
    [Fact]
    public async Task AnalyticsQueries_GroupPeopleAndRequestsByTheirRequestedDimensions()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var engineering = new Department("Engineering");
        var research = new Department("Research");
        var alice = CreateUser("Alice", engineering.Id);
        var ben = CreateUser("Ben", engineering.Id);
        var chris = CreateUser("Chris", research.Id);
        var inactive = CreateUser("Inactive", research.Id, isActive: false);
        var facilities = new RequestCategory("Facilities");
        var software = new RequestCategory("Software");

        db.Departments.AddRange(engineering, research);
        db.Users.AddRange(alice, ben, chris, inactive);
        db.RequestCategories.AddRange(facilities, software);
        db.ServiceRequests.AddRange(
            CreateRequest("Repair meeting room", alice, facilities, new DateTime(2025, 1, 5)),
            CreateRequest("Replace desk", ben, facilities, new DateTime(2025, 1, 20)),
            CreateRequest("Install analysis tool", chris, software, new DateTime(2025, 2, 12)));
        await db.SaveChangesAsync();

        var userRepository = new ApplicationUserRepository(db);
        var requestRepository = new ServiceRequestRepository(db);

        var people = await userRepository.GetPeopleCountsByDepartmentAsync();
        var categories = await requestRepository.GetRequestCountsByCategoryAsync();
        var departments = await requestRepository.GetRequestCountsByRequesterDepartmentAsync();
        var months = await requestRepository.GetMonthlyRequestCountsAsync(
            new DateTime(2025, 1, 1),
            new DateTime(2025, 3, 1));

        Assert.Collection(
            people,
            item =>
            {
                Assert.Equal("Engineering", item.DepartmentName);
                Assert.Equal(2, item.PeopleCount);
            },
            item =>
            {
                Assert.Equal("Research", item.DepartmentName);
                Assert.Equal(1, item.PeopleCount);
            });
        Assert.Collection(
            categories,
            item =>
            {
                Assert.Equal("Facilities", item.CategoryName);
                Assert.Equal(2, item.RequestCount);
            },
            item =>
            {
                Assert.Equal("Software", item.CategoryName);
                Assert.Equal(1, item.RequestCount);
            });
        Assert.Collection(
            departments,
            item =>
            {
                Assert.Equal("Engineering", item.DepartmentName);
                Assert.Equal(2, item.RequestCount);
            },
            item =>
            {
                Assert.Equal("Research", item.DepartmentName);
                Assert.Equal(1, item.RequestCount);
            });
        Assert.Collection(
            months,
            item =>
            {
                Assert.Equal(new DateTime(2025, 1, 1), item.Month);
                Assert.Equal(2, item.RequestCount);
            },
            item =>
            {
                Assert.Equal(new DateTime(2025, 2, 1), item.Month);
                Assert.Equal(1, item.RequestCount);
            });
    }

    private static ApplicationUser CreateUser(string name, Guid departmentId, bool isActive = true)
    {
        var email = $"{name.ToLowerInvariant()}@example.test";
        return new ApplicationUser(name, "Tester", departmentId, email)
        {
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            NormalizedEmail = email.ToUpperInvariant(),
            PasswordHash = "test-password-hash",
            IsActive = isActive
        };
    }

    private static ServiceRequest CreateRequest(
        string title,
        ApplicationUser requester,
        RequestCategory category,
        DateTime createdAt)
    {
        return new ServiceRequest(title, "Analytics test request", requester.Id, category.Id)
        {
            CreatedBy = requester,
            RequestCategory = category,
            CreatedAt = createdAt
        };
    }
}
