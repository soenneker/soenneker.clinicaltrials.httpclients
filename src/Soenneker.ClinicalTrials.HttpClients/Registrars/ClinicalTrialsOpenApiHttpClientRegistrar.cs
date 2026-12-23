using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.ClinicalTrials.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.ClinicalTrials.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class ClinicalTrialsOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="ClinicalTrialsOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddClinicalTrialsOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IClinicalTrialsOpenApiHttpClient, ClinicalTrialsOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="ClinicalTrialsOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddClinicalTrialsOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IClinicalTrialsOpenApiHttpClient, ClinicalTrialsOpenApiHttpClient>();

        return services;
    }
}
