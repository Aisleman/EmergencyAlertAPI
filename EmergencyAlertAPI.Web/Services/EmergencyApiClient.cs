using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace EmergencyAlertAPI.Web.Services;

public class EmergencyApiClient
{
    private readonly IHttpClientFactory _factory;
    private readonly AuthSession _session;

    public EmergencyApiClient(
        IHttpClientFactory factory,
        AuthSession session)
    {
        _factory = factory;
        _session = session;
    }

    public async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string endpoint,
        object? data = null)
    {
        var client = _factory.CreateClient("EmergencyAlertAPI");

        using var request = new HttpRequestMessage(method, endpoint);

        if (string.IsNullOrWhiteSpace(_session.Token))
            throw new UnauthorizedAccessException("Please log in.");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", _session.Token);

        Console.WriteLine(
            $"JWT attached: {!string.IsNullOrWhiteSpace(_session.Token)}");

        if (data != null)
            request.Content = JsonContent.Create(data);

        return await client.SendAsync(request);
    }

    public async Task<T?> GetAsync<T>(string endpoint)
    {
        using var response = await SendAsync(HttpMethod.Get, endpoint);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>();
    }
}