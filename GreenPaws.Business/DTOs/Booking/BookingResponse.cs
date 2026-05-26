namespace GreenPaws.Business.DTOs.Booking;

public class BookingResponse
{
    public string BookingId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ConfirmationCode { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}

public class BookingDetailsResponse
{
    public string BookingId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Service { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string PetName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
}

public class AvailableSlotsResponse
{
    public string Date { get; set; } = string.Empty;
    public List<TimeSlot> AvailableSlots { get; set; } = new();
}

public class TimeSlot
{
    public string Time { get; set; } = string.Empty;
    public bool Available { get; set; }
}
