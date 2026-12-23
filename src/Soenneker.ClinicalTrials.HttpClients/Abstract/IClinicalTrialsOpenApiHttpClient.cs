using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.ClinicalTrials.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for ClinicalTrials.
/// </summary>
public interface IClinicalTrialsOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the shared HTTP client for ClinicalTrials requests.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}


