using DriveNow.Models;

namespace DriveNow.Services;

public class CarService(HttpClient http) : ApiServiceBase(http)
{
    public Task<List<Car>> GetCarsAsync() => GetListAsync<Car>();
    public Task<Car?> GetCarAsync(string id) => GetAsync<Car>(id);
    public Task<bool> AddCarAsync(Car car) => SendAsync(HttpMethod.Post, null, car);
    public Task<bool> UpdateCarAsync(string id, Car car) => SendAsync(HttpMethod.Put, id, car);
    public Task<bool> DeleteCarAsync(string id) => DeleteAsync(id);
}
