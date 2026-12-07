using System.ComponentModel.DataAnnotations;

namespace DriveNow.Models;

public class Car
{
    public int Id { get; set; }
    [Required] public string Make { get; set; } = "";
    [Required] public string Model { get; set; } = "";
    [Range(1900, 2100)] public int Year { get; set; } = DateTime.Now.Year;
    [Range(0, 100000)] public decimal DailyRate { get; set; }
    public string Registration { get; set; } = "";
    public string Status { get; set; } = "Available";
}
