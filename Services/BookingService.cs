using DriveNow.Models;

namespace DriveNow.Services;

public class BookingService(HttpClient http) : ApiServiceBase(http)
{
    public Task<List<Booking>> GetBookingsAsync() => GetListAsync<Booking>();
    public Task<bool> AddBookingAsync(Booking booking) => SendAsync(HttpMethod.Post, null, booking);
    public Task<bool> DeleteBookingAsync(string id) => DeleteAsync(id);
}
