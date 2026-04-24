using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HttpMonitoringSystem.Client;

public class HttpClientService
{
    private readonly HttpClient _client;

    public HttpClientService()
    {
        _client = new HttpClient();
        _client.Timeout = TimeSpan.FromSeconds(5);
    }

    public async Task<string> SendAsync(string url, string method, string body)
    {
        try
        {
            if (method == "GET")
                return await _client.GetStringAsync(url);

            var content = new StringContent(body, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync(url, content);
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException ex)
        {
            return $"HTTP Error: {ex.Message}";
        }
        catch (TaskCanceledException)
        {
            return "Request timeout";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }
}