using System.Net;
using Inbox.Api.Contracts;
using Inbox.Core;

namespace Inbox.Api.IntegrationTests;

[Collection(ApiCollection.Name)]
public class MessagesEndpointTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Seed_data_and_assignment_status_agree()
    {
        var messages = await (await _client.GetAsync("/messages")).ReadAsync<List<InboxMessage>>();
        var count = await (await _client.GetAsync("/messages/count")).ReadAsync<int>();
        var cases = await (await _client.GetAsync("/cases")).ReadAsync<List<CaseFile>>();

        Assert.Equal(18, messages.Count);
        Assert.Equal(messages.Count, count);
        Assert.Equal(18, cases.Count);
        Assert.Equal(7, messages.Count(m => m.CaseNumber is not null));
        Assert.Equal("DEMO-3102", messages.Single(m => m.Id == 4).CaseNumber);
    }

    [Fact]
    public async Task Single_message_contains_its_assignment()
    {
        var message = await (await _client.GetAsync("/messages/4")).ReadAsync<InboxMessage>();

        Assert.Equal("DEMO-3102", message.CaseNumber);
    }

    [Fact]
    public async Task Unknown_message_returns_problem()
    {
        var response = await _client.GetAsync("/messages/9999");

        await response.AssertProblemAsync(HttpStatusCode.NotFound, "Nachricht nicht gefunden");
    }

    [Fact]
    public async Task Suggestion_finds_case_from_message_text()
    {
        var suggestion = await (await _client.GetAsync("/messages/1/suggestion"))
            .ReadAsync<SuggestionResponse>();

        Assert.Equal(1, suggestion.MessageId);
        Assert.Equal("DEMO-1042", suggestion.SuggestedCase?.Number);
    }

    [Theory]
    [InlineData(2)] // kein Aktenzeichen im Text
    [InlineData(17)] // Aktenzeichen DEMO-9999 existiert nicht
    public async Task Suggestion_is_null_without_known_case(int messageId)
    {
        var suggestion = await (await _client.GetAsync($"/messages/{messageId}/suggestion"))
            .ReadAsync<SuggestionResponse>();

        Assert.Equal(messageId, suggestion.MessageId);
        Assert.Null(suggestion.SuggestedCase);
    }

    [Fact]
    public async Task Suggestion_for_unknown_message_returns_problem()
    {
        var response = await _client.GetAsync("/messages/9999/suggestion");

        await response.AssertProblemAsync(HttpStatusCode.NotFound, "Nachricht nicht gefunden");
    }

    [Fact]
    public async Task Unknown_route_returns_problem()
    {
        var response = await _client.GetAsync("/gibt-es-nicht");

        await response.AssertProblemAsync(HttpStatusCode.NotFound);
    }
}
