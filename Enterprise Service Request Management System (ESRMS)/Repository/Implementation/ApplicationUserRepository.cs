using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;

public sealed class ApplicationUserRepository(AppDbContext db) : IApplicationUserRepository
{
    public Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return db.ApplicationUsers.FindAsync([id], cancellationToken).AsTask();
    }

    public Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return db.ApplicationUsers.SingleOrDefaultAsync(user => user.Email == email, cancellationToken);
    }

    public async Task<IReadOnlyList<ApplicationUser>> GetByDepartmentAsync(Guid departmentId, CancellationToken cancellationToken = default)
    {
        return await db.ApplicationUsers
            .AsNoTracking()
            .Where(user => user.DepartmentId == departmentId)
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DepartmentPeopleAnalyticsDto>> GetPeopleCountsByDepartmentAsync(
        CancellationToken cancellationToken = default)
    {
        var groupedPeople = await db.ApplicationUsers
            .AsNoTracking()
            .Where(user => user.IsActive)
            .GroupBy(user => user.Department.Name)
            .Select(group => new
            {
                DepartmentName = group.Key,
                PeopleCount = group.Count()
            })
            .OrderByDescending(item => item.PeopleCount)
            .ThenBy(item => item.DepartmentName)
            .ToListAsync(cancellationToken);

        return groupedPeople
            .Select(item => new DepartmentPeopleAnalyticsDto(item.DepartmentName, item.PeopleCount))
            .ToList();
    }

    public async Task<PagedResult<ApplicationUser>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        query.Validate();

        IQueryable<ApplicationUser> users = db.ApplicationUsers.AsNoTracking();
        if (query.IsActive.HasValue)
        {
            users = users.Where(user => user.IsActive == query.IsActive.Value);
        }

        if (query.DepartmentId.HasValue)
        {
            users = users.Where(user => user.DepartmentId == query.DepartmentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var search = $"%{query.SearchTerm.Trim()}%";
            users = users.Where(user =>
                EF.Functions.Like(user.FirstName, search) ||
                EF.Functions.Like(user.LastName, search) ||
                EF.Functions.Like(user.EmployeeNumber, search) ||
                (user.Email != null && EF.Functions.Like(user.Email, search)));
        }

        users = query.SortBy?.ToLowerInvariant() switch
        {
            "firstname" => query.SortDescending 
                ? users.OrderByDescending(user => user.FirstName) : users.OrderBy(user => user.FirstName),
            "lastname" => query.SortDescending
                ? users.OrderByDescending(user => user.LastName) : users.OrderBy(user => user.LastName),
            "employeenumber" => query.SortDescending 
                ? users.OrderByDescending(user => user.EmployeeNumber) : users.OrderBy(user => user.EmployeeNumber),
            _ => query.SortDescending ? users.OrderByDescending(user => user.CreatedAt) : users.OrderBy(user => user.CreatedAt)
        };

        var totalCount = await users.CountAsync(cancellationToken);
        var items = await users
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ApplicationUser>(items, query.PageNumber, query.PageSize, totalCount);
    }

    public Task AddAsync(ApplicationUser entity, CancellationToken cancellationToken = default) =>
        db.ApplicationUsers.AddAsync(entity, cancellationToken).AsTask();

    public void Update(ApplicationUser entity) => db.ApplicationUsers.Update(entity);

    public void Delete(ApplicationUser entity) => db.ApplicationUsers.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
