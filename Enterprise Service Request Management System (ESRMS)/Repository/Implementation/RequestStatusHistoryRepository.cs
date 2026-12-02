using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;

public sealed class RequestStatusHistoryRepository(AppDbContext db) : IRequestStatusHistoryRepository
{
    public Task<RequestStatusHistory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return db.RequestStatusHistories.FindAsync([id], cancellationToken).AsTask();
    }

    public async Task<IReadOnlyList<RequestStatusHistory>> GetByRequestAsync(Guid requestId, CancellationToken cancellationToken = default)
    {
        return await db.RequestStatusHistories
            .AsNoTracking()
            .Where(history => history.ServiceRequestId == requestId)
            .OrderBy(history => history.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<RequestStatusHistory>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        query.Validate();

        IQueryable<RequestStatusHistory> histories = db.RequestStatusHistories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var search = $"%{query.SearchTerm.Trim()}%";
            histories = histories.Where(history =>
                history.Reason != null && EF.Functions.Like(history.Reason, search));
        }

        histories = query.SortDescending
            ? histories.OrderByDescending(history => history.CreatedAt)
            : histories.OrderBy(history => history.CreatedAt);

        var totalCount = await histories.CountAsync(cancellationToken);
        var items = await histories
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<RequestStatusHistory>(items, query.PageNumber, query.PageSize, totalCount);
    }

    public Task AddAsync(RequestStatusHistory entity, CancellationToken cancellationToken = default) =>
        db.RequestStatusHistories.AddAsync(entity, cancellationToken).AsTask();

    public void Update(RequestStatusHistory entity) => db.RequestStatusHistories.Update(entity);

    public void Delete(RequestStatusHistory entity) => db.RequestStatusHistories.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
