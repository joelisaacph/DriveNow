using System.ComponentModel.DataAnnotations;

namespace DriveNow.Models;

public class Booking
{
    public int Id { get; set; }
    [Required] public string CustomerName { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "Choose a car.")]
    public int CarId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choose a location.")]
    public int LocationId { get; set; }
    [Required] public DateTime StartDate { get; set; } = DateTime.Today;
    [Required] public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);
}
