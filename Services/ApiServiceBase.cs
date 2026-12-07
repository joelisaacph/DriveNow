using System.Net.Http.Json;

namespace DriveNow.Services;

public abstract class ApiServiceBase(HttpClient http)
{
    protected async Task<List<T>> GetListAsync<T>()
    {
        using var response = await http.GetAsync("");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<T>>() ?? new();
    }

    protected async Task<T?> GetAsync<T>(string id)
    {
        using var response = await http.GetAsync(Uri.EscapeDataString(id));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    protected async Task<bool> SendAsync<T>(HttpMethod method, string? id, T item)
    {
        using var request = new HttpRequestMessage(method, id is null ? "" : Uri.EscapeDataString(id))
        { Content = JsonContent.Create(item) };
        using var response = await http.SendAsync(request);
        return response.IsSuccessStatusCode;
    }

    protected async Task<bool> DeleteAsync(string id)
    {
        using var response = await http.DeleteAsync(Uri.EscapeDataString(id));
        return response.IsSuccessStatusCode;
    }
}
