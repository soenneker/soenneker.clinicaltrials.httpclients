using Soenneker.ClinicalTrials.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.ClinicalTrials.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class ClinicalTrialsOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IClinicalTrialsOpenApiHttpClient _httpclient;

    public ClinicalTrialsOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IClinicalTrialsOpenApiHttpClient>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task UsesProviderOrigin()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress!.AbsoluteUri.TrimEnd('/')).IsEqualTo("https://clinicaltrials.gov/api/v2");
    }
}


