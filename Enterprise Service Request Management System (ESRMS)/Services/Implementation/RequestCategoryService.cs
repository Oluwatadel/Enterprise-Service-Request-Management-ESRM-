using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;

public sealed class RequestCategoryService(IRequestCategoryRepository repository) : IRequestCategoryService
{
    public async Task<RequestCategory> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Request category '{id}' was not found.");
    }

    public async Task<PagedResult<RequestCategoryDto>> GetPagedAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        var page = await repository.GetPagedAsync(query, cancellationToken);
        var items = page.Items.Select(category => new RequestCategoryDto(
            category.Id,
            category.Name,
            category.Description,
            category.IsActive,
            category.CreatedAt,
            category.UpdatedAt)).ToList();

        return new PagedResult<RequestCategoryDto>(items, page.PageNumber, page.PageSize, page.TotalCount);
    }

    public async Task<RequestCategory> CreateAsync(RequestCategory entity, CancellationToken cancellationToken = default)
    {
        await repository.AddAsync(entity, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<RequestCategory> UpdateAsync(Guid id, RequestCategory entity, CancellationToken cancellationToken = default)
    {
        if (id != entity.Id)
        {
            throw new DomainException("Request category ID mismatch.");
        }

        await GetByIdAsync(id, cancellationToken);
        entity.UpdatedAt = DateTime.UtcNow;
        repository.Update(entity);
        await repository.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await GetByIdAsync(id, cancellationToken);
        repository.Delete(category);
        await repository.SaveChangesAsync(cancellationToken);
    }
}
