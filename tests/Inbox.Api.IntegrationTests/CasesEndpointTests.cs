using System.Net;
using Inbox.Core;

namespace Inbox.Api.IntegrationTests;

[Collection(ApiCollection.Name)]
public class CasesEndpointTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Known_case_is_returned()
    {
        var caseFile = await (await _client.GetAsync("/cases/DEMO-2057")).ReadAsync<CaseFile>();

        Assert.Equal(new CaseFile("DEMO-2057", "Bitte um Rückruf"), caseFile);
    }

    [Fact]
    public async Task Unknown_case_returns_problem()
    {
        var response = await _client.GetAsync("/cases/DEMO-9999");

        await response.AssertProblemAsync(HttpStatusCode.NotFound, "Vorgang nicht gefunden");
    }

    [Fact]
    public async Task Match_finds_case_in_free_text()
    {
        var caseFile = await (await _client.GetAsync("/cases/match?messageText=Bezug%20DEMO-1042"))
            .ReadAsync<CaseFile>();

        Assert.Equal("DEMO-1042", caseFile.Number);
    }

    [Fact]
    public async Task Match_without_case_number_returns_problem()
    {
        var response = await _client.GetAsync("/cases/match?messageText=Hallo");

        await response.AssertProblemAsync(HttpStatusCode.NotFound, "Kein Vorgang erkannt");
    }

    [Fact]
    public async Task Match_without_text_returns_bad_request()
    {
        var response = await _client.GetAsync("/cases/match?messageText=");

        await response.AssertProblemAsync(HttpStatusCode.BadRequest);
    }
}
