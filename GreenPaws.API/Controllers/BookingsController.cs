using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Booking;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<BookingResponse>>> CreateBooking([FromBody] CreateBookingRequest request)
    {
        try
        {
            var result = await _bookingService.CreateBookingAsync(request);
            return CreatedAtAction(nameof(GetBooking), new { bookingId = result.BookingId }, 
                ApiResponse<BookingResponse>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<BookingResponse>.ErrorResponse("BOOKING_ERROR", ex.Message));
        }
    }

    [HttpGet("available-slots")]
    public async Task<ActionResult<ApiResponse<AvailableSlotsResponse>>> GetAvailableSlots(
        [FromQuery] string date, 
        [FromQuery] string serviceId, 
        [FromQuery] string? staffId)
    {
        try
        {
            var result = await _bookingService.GetAvailableSlotsAsync(date, serviceId, staffId);
            return Ok(ApiResponse<AvailableSlotsResponse>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<AvailableSlotsResponse>.ErrorResponse("SLOTS_ERROR", ex.Message));
        }
    }

    [HttpGet("{bookingId}")]
    public async Task<ActionResult<ApiResponse<BookingDetailsResponse>>> GetBooking(string bookingId)
    {
        try
        {
            var result = await _bookingService.GetBookingByIdAsync(bookingId);
            if (result == null)
                return NotFound(ApiResponse<BookingDetailsResponse>.ErrorResponse("BOOKING_NOT_FOUND", "Không tìm thấy booking"));

            return Ok(ApiResponse<BookingDetailsResponse>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<BookingDetailsResponse>.ErrorResponse("BOOKING_ERROR", ex.Message));
        }
    }

    [HttpDelete("{bookingId}")]
    public async Task<ActionResult<ApiResponse<string>>> CancelBooking(
        string bookingId, 
        [FromBody] CancelBookingRequest request)
    {
        try
        {
            var result = await _bookingService.CancelBookingAsync(bookingId, request.Reason, request.ConfirmationCode);
            if (!result)
                return NotFound(ApiResponse<string>.ErrorResponse("BOOKING_NOT_FOUND", "Không tìm thấy booking"));

            return Ok(ApiResponse<string>.SuccessResponse("Booking đã được hủy thành công"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.ErrorResponse("CANCEL_ERROR", ex.Message));
        }
    }
}

public class CancelBookingRequest
{
    public string Reason { get; set; } = string.Empty;
    public string ConfirmationCode { get; set; } = string.Empty;
}
