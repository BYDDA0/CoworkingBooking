namespace CoworkingBooking.Api.Models;

public class Booking
{
    public int Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = "Pending";       // Pending / Confirmed / Cancelled

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int WorkspaceId { get; set; }
    public Workspace Workspace { get; set; } = null!;

    public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();
}