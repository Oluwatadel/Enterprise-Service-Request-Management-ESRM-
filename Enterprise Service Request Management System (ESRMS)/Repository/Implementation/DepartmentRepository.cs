using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;

public sealed class DepartmentRepository(AppDbContext db) : IDepartmentRepository
{
    public Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return db.Departments.FindAsync([id], cancellationToken).AsTask();
    }

    public async Task<PagedResult<Department>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        query.Validate();

        IQueryable<Department> departments = db.Departments.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var search = $"%{query.SearchTerm.Trim()}%";
            departments = departments.Where(department =>
                EF.Functions.Like(department.Name, search) ||
                (department.Description != null && EF.Functions.Like(department.Description, search)));
        }

        departments = string.Equals(query.SortBy, "Name", StringComparison.OrdinalIgnoreCase)
            ? query.SortDescending
                ? departments.OrderByDescending(department => department.Name)
                : departments.OrderBy(department => department.Name)
            : query.SortDescending
                ? departments.OrderByDescending(department => department.CreateDate)
                : departments.OrderBy(department => department.CreateDate);

        var totalCount = await departments.CountAsync(cancellationToken);
        var items = await departments
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Department>(items, query.PageNumber, query.PageSize, totalCount);
    }

    public Task AddAsync(Department entity, CancellationToken cancellationToken = default)
    {
        return db.Departments.AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Department entity) => db.Departments.Update(entity);

    public void Delete(Department entity) => db.Departments.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
