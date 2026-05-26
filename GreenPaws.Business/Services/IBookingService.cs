using GreenPaws.Business.DTOs.Booking;

namespace GreenPaws.Business.Services;

public interface IBookingService
{
    Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request);
    Task<AvailableSlotsResponse> GetAvailableSlotsAsync(string date, string serviceId, string? staffId);
    Task<BookingDetailsResponse?> GetBookingByIdAsync(string bookingId);
    Task<bool> CancelBookingAsync(string bookingId, string reason, string confirmationCode);
}
