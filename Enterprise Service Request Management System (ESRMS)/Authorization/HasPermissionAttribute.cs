using Microsoft.AspNetCore.Authorization;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permission)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        Policy = $"{Permissions.PolicyPrefix}{permission}";
    }
}
