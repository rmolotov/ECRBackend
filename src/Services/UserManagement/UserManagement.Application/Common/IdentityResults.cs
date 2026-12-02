using Microsoft.AspNetCore.Identity;

namespace UserManagement.Application.Common;

public static class IdentityResults
{
    public static IdentityResult NotFound(string entity, string name) =>
        IdentityResult.Failed(new IdentityError { Description = $"{entity} {name} not found" });
}
