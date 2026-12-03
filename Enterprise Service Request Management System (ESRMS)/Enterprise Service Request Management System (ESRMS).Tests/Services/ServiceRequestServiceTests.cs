using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;
using Moq;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Services;

public sealed class ServiceRequestServiceTests
{
    [Fact]
    public async Task AssignAsync_AssignsActiveOfficerAndPersistsRequest()
    {
        var requestId = Guid.NewGuid();
        var officerId = Guid.NewGuid();
        var managerId = Guid.NewGuid();
        var request = new ServiceRequest(
            "Network access",
            "Restore access.",
            Guid.NewGuid(),
            Guid.NewGuid());
        var repository = new Mock<IServiceRequestRepository>();
        var users = new Mock<IApplicationUserRepository>();
        repository.Setup(item => item.GetByIdAsync(requestId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);
        repository.Setup(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        users.Setup(item => item.GetByIdAsync(officerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateUser(officerId));
        users.Setup(item => item.GetByIdAsync(managerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateUser(managerId));
        var service = CreateService(repository, users);

        var result = await service.AssignAsync(
            requestId,
            officerId,
            managerId,
            "The workstation cannot connect to the network.");

        Assert.Equal(RequestStatus.Assigned, result.RequestStatus);
        Assert.Equal(officerId, result.AssignedToId);
        Assert.Single(result.StatusHistories);
        Assert.Equal(
            "The workstation cannot connect to the network.",
            Assert.Single(result.Comments).Comment);
        repository.Verify(item => item.Update(It.IsAny<ServiceRequest>()), Times.Never);
        repository.Verify(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AssignAsync_RejectsInactiveOfficer()
    {
        var requestId = Guid.NewGuid();
        var officerId = Guid.NewGuid();
        var managerId = Guid.NewGuid();
        var request = new ServiceRequest(
            "Network access",
            "Restore access.",
            Guid.NewGuid(),
            Guid.NewGuid());
        var repository = new Mock<IServiceRequestRepository>();
        var users = new Mock<IApplicationUserRepository>();
        repository.Setup(item => item.GetByIdAsync(requestId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);
        users.Setup(item => item.GetByIdAsync(officerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateUser(officerId, isActive: false));
        var service = CreateService(repository, users);

        await Assert.ThrowsAsync<DomainException>(
            () => service.AssignAsync(requestId, officerId, managerId));

        repository.Verify(item => item.Update(It.IsAny<ServiceRequest>()), Times.Never);
        repository.Verify(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ChangeStatusAsync_RecordsReasonAndPersistsHistory()
    {
        var requestId = Guid.NewGuid();
        var changedById = Guid.NewGuid();
        var request = new ServiceRequest(
            "Network access",
            "Restore access.",
            Guid.NewGuid(),
            Guid.NewGuid());
        request.Assign(Guid.NewGuid());
        var repository = new Mock<IServiceRequestRepository>();
        var users = new Mock<IApplicationUserRepository>();
        repository.Setup(item => item.GetByIdAsync(requestId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);
        repository.Setup(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        users.Setup(item => item.GetByIdAsync(changedById, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateUser(changedById));
        var service = CreateService(repository, users);

        var result = await service.ChangeStatusAsync(
            requestId,
            RequestStatus.InProgress,
            changedById,
            "Work has started.",
            "I am checking the connection.");

        Assert.Equal(RequestStatus.InProgress, result.RequestStatus);
        var history = Assert.Single(result.StatusHistories);
        Assert.Equal(RequestStatus.Assigned, history.PreviousStatus);
        Assert.Equal(RequestStatus.InProgress, history.NewStatus);
        Assert.Equal("Work has started.", history.Reason);
        Assert.Equal("I am checking the connection.", Assert.Single(result.Comments).Comment);
    }

    [Fact]
    public async Task GetMonthlyRequestCountsAsync_IncludesEmptyMonthsInTheRequestedRange()
    {
        var currentDate = DateTime.UtcNow;
        var currentMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
        var firstMonth = currentMonth.AddMonths(-2);
        var repository = new Mock<IServiceRequestRepository>();
        repository.Setup(item => item.GetMonthlyRequestCountsAsync(
                firstMonth,
                currentMonth.AddMonths(1),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<MonthlyRequestAnalyticsDto>
            {
                new(firstMonth, 3),
                new(firstMonth.AddMonths(2), 5)
            });
        var service = CreateService(repository, new Mock<IApplicationUserRepository>());

        var result = await service.GetMonthlyRequestCountsAsync(3);

        Assert.Collection(
            result,
            item =>
            {
                Assert.Equal(firstMonth, item.Month);
                Assert.Equal(3, item.RequestCount);
            },
            item =>
            {
                Assert.Equal(firstMonth.AddMonths(1), item.Month);
                Assert.Equal(0, item.RequestCount);
            },
            item =>
            {
                Assert.Equal(firstMonth.AddMonths(2), item.Month);
                Assert.Equal(5, item.RequestCount);
            });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(61)]
    public async Task GetMonthlyRequestCountsAsync_RejectsUnsupportedMonthRanges(int months)
    {
        var repository = new Mock<IServiceRequestRepository>();
        var service = CreateService(repository, new Mock<IApplicationUserRepository>());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.GetMonthlyRequestCountsAsync(months));

        repository.Verify(item => item.GetMonthlyRequestCountsAsync(
            It.IsAny<DateTime>(),
            It.IsAny<DateTime>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    private static ApplicationUser CreateUser(Guid id, bool isActive = true) => new(
        "Taylor",
        "Morgan",
        Guid.NewGuid(),
        $"{id:N}@example.test")
    {
        Id = id,
        IsActive = isActive
    };

    private static ServiceRequestService CreateService(
        Mock<IServiceRequestRepository> repository,
        Mock<IApplicationUserRepository> users)
    {
        var statusHistories = new Mock<IRequestStatusHistoryRepository>();
        statusHistories
            .Setup(item => item.AddAsync(It.IsAny<RequestStatusHistory>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var comments = new Mock<IRequestCommentRepository>();
        comments
            .Setup(item => item.AddAsync(It.IsAny<RequestComment>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        return new ServiceRequestService(
            repository.Object,
            users.Object,
            statusHistories.Object,
            comments.Object);
    }
}
