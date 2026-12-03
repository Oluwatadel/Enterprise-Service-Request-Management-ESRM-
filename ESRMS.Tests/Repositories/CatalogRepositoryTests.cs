using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Repositories;

public sealed class CatalogRepositoryTests
{
    [Fact]
    public async Task DepartmentAndCategoryRepositories_FilterSortAndPageResults()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Departments.AddRange(
            new Department("Network Services", "Provides IT services."),
            new Department("Facilities", "Provides building services."),
            new Department("Finance", "Handles budgets."));
        db.RequestCategories.AddRange(
            new RequestCategory("Facilities", "Building repairs."),
            new RequestCategory("Network", "IT support."),
            new RequestCategory("Archived", "Old requests.") { IsActive = false });
        await db.SaveChangesAsync();

        var departments = await new DepartmentRepository(db).GetPagedAsync(new PagedQuery
        {
            SearchTerm = "services",
            SortBy = "Name",
            PageNumber = 1,
            PageSize = 1
        });
        var categories = await new RequestCategoryRepository(db).GetPagedAsync(new PagedQuery
        {
            IsActive = true,
            SortBy = "Name",
            PageSize = 10
        });

        Assert.Equal(2, departments.TotalCount);
        Assert.Equal("Facilities", Assert.Single(departments.Items).Name);
        Assert.Equal(2, categories.TotalCount);
        Assert.Equal(new[] { "Facilities", "Network" }, categories.Items.Select(item => item.Name));
    }

    [Fact]
    public async Task UserAndRoleRepositories_ApplySearchDepartmentStateAndPaging()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var department = new Department("Engineering");
        var otherDepartment = new Department("Research");
        var active = CreateUser("Taylor", "Morgan", department.Id, isActive: true);
        var inactive = CreateUser("Taylor", "Inactive", department.Id, isActive: false);
        var other = CreateUser("Morgan", "Taylor", otherDepartment.Id, isActive: true);
        db.Departments.AddRange(department, otherDepartment);
        db.Users.AddRange(active, inactive, other);
        db.Roles.AddRange(new ApplicationRole("Employee"), new ApplicationRole("Administrator"));
        await db.SaveChangesAsync();

        var userPage = await new ApplicationUserRepository(db).GetPagedAsync(new PagedQuery
        {
            SearchTerm = "Taylor",
            DepartmentId = department.Id,
            IsActive = true,
            PageSize = 1
        });
        var rolePage = await new ApplicationRoleRepository(db).GetPagedAsync(new PagedQuery
        {
            PageNumber = 2,
            PageSize = 1,
            SortDescending = true
        });

        Assert.Equal(1, userPage.TotalCount);
        Assert.Equal(active.Id, Assert.Single(userPage.Items).Id);
        Assert.Equal(2, rolePage.TotalCount);
        Assert.Equal("Administrator", Assert.Single(rolePage.Items).Name);
    }

    [Fact]
    public async Task CommentAndStatusHistoryRepositories_FilterByRequestAndSearchText()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var department = new Department("Support");
        var author = CreateUser("Taylor", "Morgan", department.Id);
        var category = new RequestCategory("Network");
        var request = new ServiceRequest("Network access", "Restore access", author.Id, category.Id)
        {
            CreatedBy = author,
            RequestCategory = category
        };
        var otherRequest = new ServiceRequest("Office supplies", "Order supplies", author.Id, category.Id)
        {
            CreatedBy = author,
            RequestCategory = category
        };
        db.Departments.Add(department);
        db.Users.Add(author);
        db.RequestCategories.Add(category);
        db.ServiceRequests.AddRange(request, otherRequest);
        db.RequestComments.AddRange(
            new RequestComment("The network cable was checked.", request.Id, author.Id)
            {
                CreatedAt = new DateTime(2025, 1, 1)
            },
            new RequestComment("Supplies were ordered.", otherRequest.Id, author.Id));
        db.RequestStatusHistories.AddRange(
            new RequestStatusHistory(request.Id, null, RequestStatus.Open, author.Id, "Request opened."),
            new RequestStatusHistory(otherRequest.Id, null, RequestStatus.Open, author.Id, "Supplies requested."));
        await db.SaveChangesAsync();

        var commentRepository = new RequestCommentRepository(db);
        var historyRepository = new RequestStatusHistoryRepository(db);
        var requestComments = await commentRepository.GetByRequestAsync(request.Id);
        var matchingComments = await commentRepository.GetPagedAsync(new PagedQuery
        {
            SearchTerm = "cable",
            PageSize = 10
        });
        var requestHistory = await historyRepository.GetByRequestAsync(request.Id);
        var matchingHistory = await historyRepository.GetPagedAsync(new PagedQuery
        {
            SearchTerm = "opened",
            PageSize = 10
        });

        Assert.Equal("The network cable was checked.", Assert.Single(requestComments).Comment);
        Assert.Equal(1, matchingComments.TotalCount);
        Assert.Equal("Request opened.", Assert.Single(requestHistory).Reason);
        Assert.Equal(1, matchingHistory.TotalCount);
    }

    private static ApplicationUser CreateUser(string firstName, string lastName, Guid departmentId, bool isActive = true)
    {
        var email = $"{firstName}.{lastName}@example.test";
        return new ApplicationUser(firstName, lastName, departmentId, email)
        {
            Id = Guid.NewGuid(),
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            NormalizedEmail = email.ToUpperInvariant(),
            PasswordHash = "test-password-hash",
            IsActive = isActive
        };
    }
}
