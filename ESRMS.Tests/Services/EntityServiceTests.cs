using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;
using Moq;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Services;

public sealed class EntityServiceTests
{
    [Fact]
    public async Task DepartmentService_MapsPageAndCreatesDepartment()
    {
        var department = new Department("Research", "Research services");
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(item => item.GetPagedAsync(It.IsAny<PagedQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Department>([department], 1, 20, 1));
        repository.Setup(item => item.AddAsync(department, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        repository.Setup(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var service = new DepartmentService(repository.Object);

        var page = await service.GetPagedAsync(new PagedQuery());
        var created = await service.CreateAsync(department);

        var dto = Assert.Single(page.Items);
        Assert.Equal(department.Id, dto.Id);
        Assert.Equal("Research", dto.Name);
        Assert.Equal(1, page.TotalCount);
        Assert.Same(department, created);
        repository.Verify(item => item.AddAsync(department, It.IsAny<CancellationToken>()), Times.Once);
        repository.Verify(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(1));
    }

    [Fact]
    public async Task DepartmentService_UpdatesAndDeletesExistingDepartment()
    {
        var department = new Department("Research") { CreatedBy = "administrator" };
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(item => item.GetByIdAsync(department.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(department);
        repository.Setup(item => item.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new DepartmentService(repository.Object);

        var updated = await service.UpdateAsync(department.Id, department);
        await service.DeleteAsync(department.Id);

        Assert.Same(department, updated);
        repository.Verify(item => item.Update(department), Times.Once);
        repository.Verify(item => item.Delete(department), Times.Once);
        repository.Verify(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task DepartmentService_ThrowsWhenDepartmentDoesNotExistOrIdsDoNotMatch()
    {
        var missingId = Guid.NewGuid();
        var department = new Department("Research");
        var repository = new Mock<IDepartmentRepository>();
        var service = new DepartmentService(repository.Object);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(missingId));
        await Assert.ThrowsAsync<DomainException>(() => service.UpdateAsync(missingId, department));
    }

    [Fact]
    public async Task RequestCategoryService_MapsPageAndUpdatesTimestamp()
    {
        var category = new RequestCategory("Facilities", "Building services") { IsActive = false };
        var repository = new Mock<IRequestCategoryRepository>();
        repository.Setup(item => item.GetPagedAsync(It.IsAny<PagedQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<RequestCategory>([category], 2, 10, 11));
        repository.Setup(item => item.GetByIdAsync(category.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        repository.Setup(item => item.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new RequestCategoryService(repository.Object);

        var page = await service.GetPagedAsync(new PagedQuery { PageNumber = 2, PageSize = 10 });
        var beforeUpdate = DateTime.UtcNow;
        var updated = await service.UpdateAsync(category.Id, category);

        var dto = Assert.Single(page.Items);
        Assert.Equal("Facilities", dto.Name);
        Assert.False(dto.IsActive);
        Assert.Equal(2, page.PageNumber);
        Assert.Equal(11, page.TotalCount);
        Assert.Same(category, updated);
        Assert.True(category.UpdatedAt >= beforeUpdate);
        repository.Verify(item => item.Update(category), Times.Once);
    }

    [Fact]
    public async Task RequestCategoryService_CreatesDeletesAndRejectsMissingCategory()
    {
        var category = new RequestCategory("Facilities");
        var repository = new Mock<IRequestCategoryRepository>();
        repository.Setup(item => item.AddAsync(category, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        repository.Setup(item => item.GetByIdAsync(category.Id, It.IsAny<CancellationToken>())).ReturnsAsync(category);
        repository.Setup(item => item.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new RequestCategoryService(repository.Object);

        Assert.Same(category, await service.CreateAsync(category));
        await service.DeleteAsync(category.Id);
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(Guid.NewGuid()));

        repository.Verify(item => item.Delete(category), Times.Once);
        repository.Verify(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task RequestStatusHistoryService_MapsPageAndDelegatesRequestLookup()
    {
        var requestId = Guid.NewGuid();
        var history = new RequestStatusHistory(
            requestId,
            RequestStatus.Open,
            RequestStatus.Assigned,
            Guid.NewGuid(),
            "Assigned for investigation.");
        IReadOnlyList<RequestStatusHistory> histories = [history];
        var repository = new Mock<IRequestStatusHistoryRepository>();
        repository.Setup(item => item.GetPagedAsync(It.IsAny<PagedQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<RequestStatusHistory>([history], 1, 10, 1));
        repository.Setup(item => item.GetByRequestAsync(requestId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(histories);
        repository.Setup(item => item.AddAsync(history, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        repository.Setup(item => item.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new RequestStatusHistoryService(repository.Object);

        var page = await service.GetPagedAsync(new PagedQuery { PageSize = 10 });
        var byRequest = await service.GetByRequestAsync(requestId);
        var created = await service.CreateAsync(history);

        var dto = Assert.Single(page.Items);
        Assert.Equal(requestId, dto.ServiceRequestId);
        Assert.Equal(RequestStatus.Open, dto.PreviousStatus);
        Assert.Equal(RequestStatus.Assigned, dto.NewStatus);
        Assert.Equal("Assigned for investigation.", dto.Reason);
        Assert.Same(history, Assert.Single(byRequest));
        Assert.Same(history, created);
        repository.Verify(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RequestStatusHistoryService_ThrowsForMissingHistory()
    {
        var repository = new Mock<IRequestStatusHistoryRepository>();
        var service = new RequestStatusHistoryService(repository.Object);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task ApplicationUserService_MapsPageAndDelegatesDepartmentAnalytics()
    {
        var user = CreateUser("Taylor", Guid.NewGuid());
        var peopleCounts = new List<DepartmentPeopleAnalyticsDto>
        {
            new("Research", 1)
        };
        IReadOnlyList<DepartmentPeopleAnalyticsDto> expectedCounts = peopleCounts;
        IReadOnlyList<ApplicationUser> expectedUsers = [user];
        var repository = new Mock<IApplicationUserRepository>();
        repository.Setup(item => item.GetPagedAsync(It.IsAny<PagedQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<ApplicationUser>([user], 1, 10, 1));
        repository.Setup(item => item.GetPeopleCountsByDepartmentAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedCounts);
        repository.Setup(item => item.GetByDepartmentAsync(user.DepartmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedUsers);
        var service = new ApplicationUserService(repository.Object);

        var page = await service.GetPagedAsync(new PagedQuery { PageSize = 10 });
        var counts = await service.GetPeopleCountsByDepartmentAsync();
        var departmentUsers = await service.GetByDepartmentAsync(user.DepartmentId);

        var dto = Assert.Single(page.Items);
        Assert.Equal(user.Id, dto.Id);
        Assert.Equal(user.EmployeeNumber, dto.EmployeeNumber);
        Assert.Equal("Research", Assert.Single(counts).DepartmentName);
        Assert.Same(user, Assert.Single(departmentUsers));
    }

    [Fact]
    public async Task ApplicationUserService_CreatesUpdatesAndDeletesExistingUser()
    {
        var user = CreateUser("Taylor", Guid.NewGuid());
        var repository = new Mock<IApplicationUserRepository>();
        repository.Setup(item => item.GetByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        repository.Setup(item => item.GetByEmailAsync(user.Email!, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        repository.Setup(item => item.AddAsync(user, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        repository.Setup(item => item.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new ApplicationUserService(repository.Object);

        Assert.Same(user, await service.GetByIdAsync(user.Id));
        Assert.Same(user, await service.GetByEmailAsync(user.Email!));
        Assert.Same(user, await service.CreateAsync(user));
        var updated = await service.UpdateAsync(user.Id, user);
        await service.DeleteAsync(user.Id);

        Assert.Same(user, updated);
        Assert.NotNull(user.UpdatedAt);
        repository.Verify(item => item.Update(user), Times.Once);
        repository.Verify(item => item.Delete(user), Times.Once);
        repository.Verify(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(3));
    }

    [Fact]
    public async Task ApplicationUserService_RejectsIdMismatchAndMissingUsers()
    {
        var user = CreateUser("Taylor", Guid.NewGuid());
        var repository = new Mock<IApplicationUserRepository>();
        var service = new ApplicationUserService(repository.Object);

        await Assert.ThrowsAsync<DomainException>(() => service.UpdateAsync(Guid.NewGuid(), user));
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(Guid.NewGuid()));
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByEmailAsync("missing@example.test"));
    }

    private static ApplicationUser CreateUser(string name, Guid departmentId)
    {
        var email = $"{name.ToLowerInvariant()}@example.test";
        return new ApplicationUser(name, "Tester", departmentId, email)
        {
            Id = Guid.NewGuid(),
            UserName = email,
            PasswordHash = "test-password-hash"
        };
    }
}
