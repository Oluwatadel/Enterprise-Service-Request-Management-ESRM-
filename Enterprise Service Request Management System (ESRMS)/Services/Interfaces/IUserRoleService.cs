namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;

public interface IUserRoleService
{
    Task<IReadOnlyList<string>> GetRolesForUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task AddUserToRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default);

    Task RemoveUserFromRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default);
}
