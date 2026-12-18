namespace CoworkingBooking.Api.Models;

public class Workspace
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;      // "OpenSpace", "MeetingRoom", "Cabinet"
    public int Capacity { get; set; }
    public decimal PricePerHour { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}