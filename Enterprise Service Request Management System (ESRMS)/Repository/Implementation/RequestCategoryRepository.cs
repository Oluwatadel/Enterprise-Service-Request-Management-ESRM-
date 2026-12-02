using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;

public sealed class RequestCategoryRepository(AppDbContext db) : IRequestCategoryRepository
{
    public Task<RequestCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return db.RequestCategories.FindAsync([id], cancellationToken).AsTask();
    }

    public async Task<PagedResult<RequestCategory>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        query.Validate();

        IQueryable<RequestCategory> categories = db.RequestCategories.AsNoTracking();
        if (query.IsActive.HasValue)
        {
            categories = categories.Where(category => category.IsActive == query.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var search = $"%{query.SearchTerm.Trim()}%";
            categories = categories.Where(category =>
                EF.Functions.Like(category.Name, search) ||
                (category.Description != null && EF.Functions.Like(category.Description, search)));
        }

        categories = string.Equals(query.SortBy, "Name", StringComparison.OrdinalIgnoreCase)
            ? query.SortDescending
                ? categories.OrderByDescending(category => category.Name)
                : categories.OrderBy(category => category.Name)
            : query.SortDescending
                ? categories.OrderByDescending(category => category.CreatedAt)
                : categories.OrderBy(category => category.CreatedAt);

        var totalCount = await categories.CountAsync(cancellationToken);
        var items = await categories
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<RequestCategory>(items, query.PageNumber, query.PageSize, totalCount);
    }

    public Task AddAsync(RequestCategory entity, CancellationToken cancellationToken = default) =>
        db.RequestCategories.AddAsync(entity, cancellationToken).AsTask();

    public void Update(RequestCategory entity) => db.RequestCategories.Update(entity);

    public void Delete(RequestCategory entity) => db.RequestCategories.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
