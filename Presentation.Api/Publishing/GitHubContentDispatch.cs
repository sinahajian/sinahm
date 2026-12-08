using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using SinaHM.Data.Publishing;

namespace SinaHM.Presentation.Api.Publishing;

public sealed class GitHubContentDispatch(HttpClient client, IOptions<ContentPublishingOptions> options)
{
    public async Task SendAsync(long eventId, CancellationToken cancellationToken)
    {
        var config = options.Value;
        using var request = new HttpRequestMessage(HttpMethod.Post,
            $"https://api.github.com/repos/{config.Repository}/dispatches");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", config.GitHubToken);
        request.Headers.Accept.ParseAdd("application/vnd.github+json");
        request.Headers.UserAgent.ParseAdd("SinaHM-ContentPublisher/1.0");
        request.Headers.Add("X-GitHub-Api-Version", "2022-11-28");
        request.Content = JsonContent.Create(new
        {
            event_type = "content-published",
            client_payload = new { event_id = eventId.ToString(), source = "admin-api" },
        });
        using var response = await client.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            // Do not log request headers, tokens or response bodies.
            throw new HttpRequestException($"Content dispatch returned HTTP {(int)response.StatusCode}.");
    }
}
