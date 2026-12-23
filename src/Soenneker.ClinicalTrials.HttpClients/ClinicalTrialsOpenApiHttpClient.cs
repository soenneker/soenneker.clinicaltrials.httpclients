using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.ClinicalTrials.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.ClinicalTrials.HttpClients;

public sealed class ClinicalTrialsOpenApiHttpClient : IClinicalTrialsOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://clinicaltrials.gov/api/v2";

    public ClinicalTrialsOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(ClinicalTrialsOpenApiHttpClient), (config: _config, baseUrl: _config["ClinicalTrials:ClientBaseUrl"] ?? _prodBaseUrl), static state =>
        {
            var origin = new Uri(state.baseUrl);
            return new HttpClientOptions
            {
                BaseAddress = origin,
                AllowAutoRedirect = false
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(ClinicalTrialsOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(ClinicalTrialsOpenApiHttpClient));
    }
}


