using DriveNow.Models;

namespace DriveNow.Services;

public class LocationService(HttpClient http) : ApiServiceBase(http)
{
    public Task<List<Location>> GetLocationsAsync() => GetListAsync<Location>();
    public Task<Location?> GetLocationAsync(string id) => GetAsync<Location>(id);
}
