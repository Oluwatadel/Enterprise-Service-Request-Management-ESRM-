using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;

public sealed class RequestCommentRepository(AppDbContext db) : IRequestCommentRepository
{
    public Task<RequestComment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return db.RequestComments.FindAsync([id], cancellationToken).AsTask();
    }

    public async Task<IReadOnlyList<RequestComment>> GetByRequestAsync(Guid requestId, CancellationToken cancellationToken = default)
    {
        return await db.RequestComments
            .AsNoTracking()
            .Where(comment => comment.ServiceRequestId == requestId)
            .OrderBy(comment => comment.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<RequestComment>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        query.Validate();

        IQueryable<RequestComment> comments = db.RequestComments.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var search = $"%{query.SearchTerm.Trim()}%";
            comments = comments.Where(comment => EF.Functions.Like(comment.Comment, search));
        }

        comments = query.SortDescending
            ? comments.OrderByDescending(comment => comment.CreatedAt)
            : comments.OrderBy(comment => comment.CreatedAt);

        var totalCount = await comments.CountAsync(cancellationToken);
        var items = await comments
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<RequestComment>(items, query.PageNumber, query.PageSize, totalCount);
    }

    public Task AddAsync(RequestComment entity, CancellationToken cancellationToken = default) =>
        db.RequestComments.AddAsync(entity, cancellationToken).AsTask();

    public void Update(RequestComment entity) => db.RequestComments.Update(entity);

    public void Delete(RequestComment entity) => db.RequestComments.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
