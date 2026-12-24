namespace Protocolo.Api.Modules.Access.Application;

public static class AccessApplication
{
    public static IServiceCollection AddAccessApplication(this IServiceCollection services) =>
        services.AddSingleton<ICurrentUserReader, CurrentUserReader>();
}
