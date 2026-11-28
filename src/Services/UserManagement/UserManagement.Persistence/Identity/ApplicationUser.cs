using Microsoft.AspNetCore.Identity;

namespace UserManagement.Persistence.Identity;

// Identity account only (credentials, logins, roles). Game data lives in Core's PlayerProfile with the same Id.
public class ApplicationUser : IdentityUser<Guid>;
