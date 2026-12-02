using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Repository.Implementation;

public sealed class ApplicationRoleRepository(AppDbContext db) : IApplicationRoleRepository
{
    public async Task<PagedResult<ApplicationRole>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        query.Validate();

        IQueryable<ApplicationRole> roles = db.ApplicationRoles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var search = $"%{query.SearchTerm.Trim()}%";
            roles = roles.Where(role =>
                (role.Name != null && EF.Functions.Like(role.Name, search)) ||
                (role.Description != null && EF.Functions.Like(role.Description, search)));
        }

        roles = query.SortDescending
            ? roles.OrderByDescending(role => role.Name)
            : roles.OrderBy(role => role.Name);

        var totalCount = await roles.CountAsync(cancellationToken);
        var items = await roles
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ApplicationRole>(items, query.PageNumber, query.PageSize, totalCount);
    }

}
