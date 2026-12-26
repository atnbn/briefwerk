using System.Net;
using System.Net.Http.Json;
using Inbox.Core;

namespace Inbox.Api.IntegrationTests;

/// <summary>
/// Nachricht 2 hat im Demobestand keine Zuordnung. Jeder Test hinterlässt sie wieder so.
/// </summary>
[Collection(ApiCollection.Name)]
public class AssignmentEndpointTests(ApiFactory factory)
{
    private const string Assignment = "/messages/2/assignment";
    private const string First = "DEMO-1042";
    private const string Second = "DEMO-2057";

    private readonly HttpClient _client = factory.CreateClient();

    private Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, string caseNumber) =>
        _client.SendAsync(
            new HttpRequestMessage(method, path) { Content = JsonContent.Create(new { caseNumber }) }
        );

    public static TheoryData<string> WriteMethods => ["POST", "PATCH"];

    [Theory]
    [MemberData(nameof(WriteMethods))]
    public async Task Invalid_requests_never_create_an_assignment(string method)
    {
        var httpMethod = HttpMethod.Parse(method);

        await (await SendAsync(httpMethod, Assignment, " "))
            .AssertProblemAsync(HttpStatusCode.BadRequest, "Aktenzeichen fehlt");
        await (await SendAsync(httpMethod, Assignment, "DEMO-9999"))
            .AssertProblemAsync(HttpStatusCode.NotFound, "Vorgang nicht gefunden");
        await (await SendAsync(httpMethod, "/messages/9999/assignment", First))
            .AssertProblemAsync(HttpStatusCode.NotFound, "Nachricht nicht gefunden");

        await (await _client.GetAsync(Assignment))
            .AssertProblemAsync(HttpStatusCode.NotFound, "Zuordnung nicht gefunden");
    }

    [Fact]
    public async Task Patch_without_existing_assignment_returns_problem()
    {
        var response = await SendAsync(HttpMethod.Patch, Assignment, First);

        await response.AssertProblemAsync(HttpStatusCode.NotFound, "Zuordnung nicht gefunden");
    }

    [Fact]
    public async Task Delete_for_unknown_message_returns_problem()
    {
        var response = await _client.DeleteAsync("/messages/9999/assignment");

        await response.AssertProblemAsync(HttpStatusCode.NotFound, "Nachricht nicht gefunden");
    }

    [Fact]
    public async Task Assignment_lifecycle_conflict_failed_update_and_idempotent_deletion()
    {
        try
        {
            // Anlegen: 201 mit Location-Header
            var created = await SendAsync(HttpMethod.Post, Assignment, First);
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            Assert.EndsWith(
                "/messages/2/assignment",
                created.Headers.Location?.ToString(),
                StringComparison.OrdinalIgnoreCase
            );
            var assignment = await created.Content.ReadFromJsonAsync<MessageAssignment>();
            Assert.Equal(new MessageAssignment(2, First), assignment);

            // Zweites POST ist ein Konflikt, die erste Zuordnung bleibt
            await (await SendAsync(HttpMethod.Post, Assignment, Second))
                .AssertProblemAsync(HttpStatusCode.Conflict, "Bereits zugeordnet");

            // Fehlgeschlagenes PATCH ändert nichts
            await (await SendAsync(HttpMethod.Patch, Assignment, "DEMO-9999"))
                .AssertProblemAsync(HttpStatusCode.NotFound, "Vorgang nicht gefunden");
            Assert.Equal(assignment, await (await _client.GetAsync(Assignment)).ReadAsync<MessageAssignment>());

            // Ändern per PATCH
            var updated = await SendAsync(HttpMethod.Patch, Assignment, Second);
            Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
            var messages = await (await _client.GetAsync("/messages")).ReadAsync<List<InboxMessage>>();
            Assert.Equal(Second, messages.Single(m => m.Id == 2).CaseNumber);

            // Entfernen ist idempotent, Nachricht und Vorgang bleiben erhalten
            Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(Assignment)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(Assignment)).StatusCode);
            await (await _client.GetAsync(Assignment)).AssertProblemAsync(HttpStatusCode.NotFound);
            Assert.Null((await (await _client.GetAsync("/messages/2")).ReadAsync<InboxMessage>()).CaseNumber);
            Assert.Equal(Second, (await (await _client.GetAsync("/cases/" + Second)).ReadAsync<CaseFile>()).Number);
        }
        finally
        {
            await _client.DeleteAsync(Assignment);
        }
    }
}
