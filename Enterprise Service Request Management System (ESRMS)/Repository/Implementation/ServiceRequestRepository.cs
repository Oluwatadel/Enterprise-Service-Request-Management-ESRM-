using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;

public sealed class ServiceRequestRepository(AppDbContext db) : IServiceRequestRepository
{
    public Task<ServiceRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return db.ServiceRequests.FindAsync([id], cancellationToken).AsTask();
    }

    public Task<ServiceRequest?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return db.ServiceRequests
            .AsNoTracking()
            .Include(request => request.CreatedBy)
                .ThenInclude(user => user.Department)
            .Include(request => request.AssignedTo)
            .Include(request => request.RequestCategory)
            .Include(request => request.Comments)
                .ThenInclude(comment => comment.CreatedBy)
            .Include(request => request.StatusHistories)
                .ThenInclude(history => history.ChangedBy)
            .SingleOrDefaultAsync(request => request.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<ServiceRequest>> GetByCreatorAsync(Guid creatorId, CancellationToken cancellationToken = default)
    {
        return await db.ServiceRequests
            .AsNoTracking()
            .Where(request => request.CreatedById == creatorId)
            .OrderByDescending(request => request.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ServiceRequest>> GetByAssigneeAsync(Guid assigneeId, CancellationToken cancellationToken = default)
    {
        return await db.ServiceRequests
            .AsNoTracking()
            .Where(request => request.AssignedToId == assigneeId)
            .OrderByDescending(request => request.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<ServiceRequest>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        query.Validate();

        IQueryable<ServiceRequest> requests = db.ServiceRequests.AsNoTracking();
        if (query.CategoryId.HasValue)
        {
            requests = requests.Where(request => request.RequestCategoryId == query.CategoryId.Value);
        }

        if (query.CreatorId.HasValue)
        {
            requests = requests.Where(request => request.CreatedById == query.CreatorId.Value);
        }

        if (query.AssigneeId.HasValue)
        {
            requests = requests.Where(request => request.AssignedToId == query.AssigneeId.Value);
        }

        if (query.AccessibleToUserId.HasValue)
        {
            var userId = query.AccessibleToUserId.Value;
            requests = requests.Where(request =>
                request.CreatedById == userId || request.AssignedToId == userId);
        }

        if (query.DepartmentId.HasValue)
        {
            requests = requests.Where(request => request.CreatedBy.DepartmentId == query.DepartmentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            if (!Enum.TryParse<RequestStatus>(query.Status, true, out var status))
            {
                throw new ArgumentException("The status filter is invalid.", nameof(query));
            }

            requests = requests.Where(request => request.RequestStatus == status);
        }

        if (!string.IsNullOrWhiteSpace(query.Priority))
        {
            if (!Enum.TryParse<RequestPriority>(query.Priority, true, out var priority))
            {
                throw new ArgumentException("The priority filter is invalid.", nameof(query));
            }

            requests = requests.Where(request => request.RequestPriority == priority);
        }

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var search = $"%{query.SearchTerm.Trim()}%";
            requests = requests.Where(request =>
                EF.Functions.Like(request.Title, search) ||
                EF.Functions.Like(request.Description, search));
        }

        requests = string.Equals(query.SortBy, "Title", StringComparison.OrdinalIgnoreCase)
            ? query.SortDescending
                ? requests.OrderByDescending(request => request.Title)
                : requests.OrderBy(request => request.Title)
            : query.SortDescending
                ? requests.OrderByDescending(request => request.CreatedAt)
                : requests.OrderBy(request => request.CreatedAt);

        var totalCount = await requests.CountAsync(cancellationToken);
        var items = await requests
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ServiceRequest>(items, query.PageNumber, query.PageSize, totalCount);
    }

    public async Task<IReadOnlyList<RequestCategoryAnalyticsDto>> GetRequestCountsByCategoryAsync(
        CancellationToken cancellationToken = default)
    {
        var groupedRequests = await db.ServiceRequests
            .AsNoTracking()
            .GroupBy(request => request.RequestCategory == null
                ? "Uncategorized"
                : request.RequestCategory.Name)
            .Select(group => new
            {
                CategoryName = group.Key,
                RequestCount = group.Count()
            })
            .OrderByDescending(item => item.RequestCount)
            .ThenBy(item => item.CategoryName)
            .ToListAsync(cancellationToken);

        return groupedRequests
            .Select(item => new RequestCategoryAnalyticsDto(item.CategoryName, item.RequestCount))
            .ToList();
    }

    public async Task<IReadOnlyList<RequestDepartmentAnalyticsDto>> GetRequestCountsByRequesterDepartmentAsync(
        CancellationToken cancellationToken = default)
    {
        var groupedRequests = await db.ServiceRequests
            .AsNoTracking()
            .GroupBy(request => request.CreatedBy.Department.Name)
            .Select(group => new
            {
                DepartmentName = group.Key,
                RequestCount = group.Count()
            })
            .OrderByDescending(item => item.RequestCount)
            .ThenBy(item => item.DepartmentName)
            .ToListAsync(cancellationToken);

        return groupedRequests
            .Select(item => new RequestDepartmentAnalyticsDto(item.DepartmentName, item.RequestCount))
            .ToList();
    }

    public async Task<IReadOnlyList<MonthlyRequestAnalyticsDto>> GetMonthlyRequestCountsAsync(
        DateTime fromInclusive,
        DateTime toExclusive,
        CancellationToken cancellationToken = default)
    {
        var groupedRequests = await db.ServiceRequests
            .AsNoTracking()
            .Where(request => request.CreatedAt >= fromInclusive && request.CreatedAt < toExclusive)
            .GroupBy(request => new { request.CreatedAt.Year, request.CreatedAt.Month })
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                RequestCount = group.Count()
            })
            .ToListAsync(cancellationToken);

        return groupedRequests
            .Select(item => new MonthlyRequestAnalyticsDto(
                new DateTime(item.Year, item.Month, 1),
                item.RequestCount))
            .OrderBy(item => item.Month)
            .ToList();
    }

    public Task AddAsync(ServiceRequest entity, CancellationToken cancellationToken = default) =>
        db.ServiceRequests.AddAsync(entity, cancellationToken).AsTask();

    public void Update(ServiceRequest entity)
    {
        var entry = db.Entry(entity);
        if (entry.State == EntityState.Detached)
        {
            db.ServiceRequests.Attach(entity);
            entry = db.Entry(entity);
        }

        if (entry.State != EntityState.Added)
        {
            entry.State = EntityState.Modified;
        }
    }

    public void Delete(ServiceRequest entity) => db.ServiceRequests.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
