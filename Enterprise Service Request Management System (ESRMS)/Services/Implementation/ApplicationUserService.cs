using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;

public sealed class ApplicationUserService(IApplicationUserRepository repository) : IApplicationUserService
{
    public async Task<ApplicationUser> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"User '{id}' was not found.");
    }

    public async Task<ApplicationUser> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await repository.GetByEmailAsync(email, cancellationToken)
            ?? throw new NotFoundException($"User '{email}' was not found.");
    }

    public async Task<PagedResult<ApplicationUserDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        var page = await repository.GetPagedAsync(query, cancellationToken);
        var items = page.Items.Select(user => new ApplicationUserDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.EmployeeNumber,
            user.Email,
            user.DepartmentId,
            user.IsActive,
            user.CreatedAt,
            user.UpdatedAt)).ToList();

        return new PagedResult<ApplicationUserDto>(items, page.PageNumber, page.PageSize, page.TotalCount);
    }

    public Task<IReadOnlyList<ApplicationUser>> GetByDepartmentAsync(Guid departmentId, CancellationToken cancellationToken = default)
    {
        return repository.GetByDepartmentAsync(departmentId, cancellationToken);
    }

    public Task<IReadOnlyList<DepartmentPeopleAnalyticsDto>> GetPeopleCountsByDepartmentAsync(
        CancellationToken cancellationToken = default)
    {
        return repository.GetPeopleCountsByDepartmentAsync(cancellationToken);
    }

    public async Task<ApplicationUser> CreateAsync(ApplicationUser entity, CancellationToken cancellationToken = default)
    {
        await repository.AddAsync(entity, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<ApplicationUser> UpdateAsync(Guid id, ApplicationUser entity, CancellationToken cancellationToken = default)
    {
        if (id != entity.Id)
        {
            throw new DomainException("User ID mismatch.");
        }

        await GetByIdAsync(id, cancellationToken);
        entity.UpdatedAt = DateTime.UtcNow;
        repository.Update(entity);
        await repository.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await GetByIdAsync(id, cancellationToken);
        repository.Delete(user);
        await repository.SaveChangesAsync(cancellationToken);
    }
}
