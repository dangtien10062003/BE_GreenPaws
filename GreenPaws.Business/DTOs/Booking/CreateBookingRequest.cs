namespace GreenPaws.Business.DTOs.Booking;

public class CreateBookingRequest
{
    public string ServiceId { get; set; } = string.Empty;
    public string PetType { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string? StaffId { get; set; }
    public PetInfoDto PetInfo { get; set; } = new();
    public OwnerInfoDto OwnerInfo { get; set; } = new();
    public string? Notes { get; set; }
}

public class PetInfoDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Weight { get; set; }
}

public class OwnerInfoDto
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
