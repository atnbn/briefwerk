using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace Inbox.Api.IntegrationTests;

internal static class HttpAssertions
{
    /// <summary>
    /// Prüft, dass die Antwort ein ProblemDetails-Fehler mit Status und Titel ist.
    /// </summary>
    public static async Task<ProblemDetails> AssertProblemAsync(
        this HttpResponseMessage response,
        HttpStatusCode status,
        string? title = null
    )
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.NotNull(problem);
        Assert.Equal((int)status, problem.Status);
        Assert.False(string.IsNullOrWhiteSpace(problem.Title));

        if (title is not null)
        {
            Assert.Equal(title, problem.Title);
        }

        return problem;
    }

    public static async Task<T> ReadAsync<T>(this HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<T>();

        Assert.NotNull(body);
        return body;
    }
}
