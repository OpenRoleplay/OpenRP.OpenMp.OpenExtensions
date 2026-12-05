using Microsoft.Extensions.DependencyInjection;
using SampSharp.Entities;

namespace OpenRP.OpenMp.OpenExtensions;

/// <summary>Registers the Open Extensions bindings in a SampSharp host.</summary>
public static class ServiceCollectionOpenExtensionsExtensions
{
    /// <summary>
    /// Registers <see cref="IOpenExtensionsService"/> and the system that raises the component's events. Call it
    /// from ConfigureServices.
    /// </summary>
    public static IServiceCollection AddOpenExtensions(this IServiceCollection services)
    {
        services.AddSingleton<IOpenExtensionsService, OpenExtensionsService>();
        services.AddSystem<OpenExtensionsEventSystem>();
        return services;
    }
}
