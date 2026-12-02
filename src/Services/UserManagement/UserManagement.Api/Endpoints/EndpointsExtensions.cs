namespace UserManagement.Api.Endpoints;

public static class EndpointsExtensions
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointRouteBuilder MapEndpoints() =>
            endpoints
                .MapUsersEndpoints()
                .MapProfilesEndpoints()
                .MapRolesEndpoints();
    }
}
