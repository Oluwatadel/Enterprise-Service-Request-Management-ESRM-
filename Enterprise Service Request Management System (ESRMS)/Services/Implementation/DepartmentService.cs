using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;

public sealed class DepartmentService(IDepartmentRepository repository) : IDepartmentService
{
    public async Task<Department> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Department '{id}' was not found.");
    }

    public async Task<PagedResult<DepartmentDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        var page = await repository.GetPagedAsync(query, cancellationToken);
        var items = page.Items.Select(department => new DepartmentDto(
            department.Id,
            department.Name,
            department.Description,
            department.CreateDate,
            department.CreatedBy)).ToList();

        return new PagedResult<DepartmentDto>(items, page.PageNumber, page.PageSize, page.TotalCount);
    }

    public async Task<Department> CreateAsync(Department entity, CancellationToken cancellationToken = default)
    {
        await repository.AddAsync(entity, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<Department> UpdateAsync(Guid id, Department entity, CancellationToken cancellationToken = default)
    {
        if (id != entity.Id)
        {
            throw new DomainException("Department ID mismatch.");
        }

        await GetByIdAsync(id, cancellationToken);
        repository.Update(entity);
        await repository.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var department = await GetByIdAsync(id, cancellationToken);
        repository.Delete(department);
        await repository.SaveChangesAsync(cancellationToken);
    }
}
