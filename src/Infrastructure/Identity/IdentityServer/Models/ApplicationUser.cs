using System;
using Microsoft.AspNetCore.Identity;

namespace IdentityServer.Models;

// Copy of UserManagement's ApplicationUser over the same AspNet* tables; keep the two in sync.
public sealed class ApplicationUser : IdentityUser<Guid>
{
}
