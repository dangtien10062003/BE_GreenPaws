using GreenPaws.Business.DTOs.Booking;
using GreenPaws.Data;
using GreenPaws.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GreenPaws.Business.Services;

public class BookingService : IBookingService
{
    private readonly GreenPawsDbContext _context;

    public BookingService(GreenPawsDbContext context)
    {
        _context = context;
    }

    public async Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request)
    {
        // 1. Kiểm tra service có tồn tại không
        var service = await _context.Services.FirstOrDefaultAsync(s => s.ServiceId.ToString() == request.ServiceId);
        if (service == null)
            throw new ArgumentException("Service not found");

        // 2. Tìm hoặc tạo User (Customer)
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.OwnerInfo.Email);
        if (user == null)
        {
            user = new User
            {
                Email = request.OwnerInfo.Email,
                DisplayName = request.OwnerInfo.Name,
                Phone = request.OwnerInfo.Phone,
                Role = "customer",
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync(); // Lưu để có user_id
        }

        // 3. Tìm hoặc tạo Owner
        var owner = await _context.Owners.FirstOrDefaultAsync(o => o.UserId == user.UserId);
        if (owner == null)
        {
            owner = new Owner
            {
                UserId = user.UserId,
                CreatedAt = DateTimeOffset.UtcNow
            };
            _context.Owners.Add(owner);
            await _context.SaveChangesAsync(); // Lưu để có owner_id
        }

        // 4. Tìm hoặc tạo Pet
        var pet = await _context.Pets.FirstOrDefaultAsync(p => 
            p.OwnerId == owner.OwnerId && 
            p.Name == request.PetInfo.Name);
        
        if (pet == null)
        {
            pet = new Pet
            {
                OwnerId = owner.OwnerId,
                Name = request.PetInfo.Name,
                Species = request.PetType,
                Notes = $"Weight: {request.PetInfo.Weight}kg",
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };
            _context.Pets.Add(pet);
            await _context.SaveChangesAsync(); // Lưu để có pet_id
        }

        // 5. Tạo Appointment (Booking)
        var startTime = DateTimeOffset.Parse($"{request.Date}T{request.Time}:00+07:00");
        var appointment = new Appointment
        {
            PetId = pet.PetId,
            ServiceId = service.ServiceId,
            StartTime = startTime,
            EndTime = startTime.AddMinutes(service.DurationMinutes),
            Status = "pending",
            Notes = request.Notes,
            CreatedByUserId = user.UserId,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        // 6. Tạo response
        var bookingId = $"BK{appointment.StartTime:yyyyMMdd}{appointment.AppointmentId:D3}";
        var confirmationCode = $"GP{new Random().Next(100000, 999999)}";

        return new BookingResponse
        {
            BookingId = bookingId,
            Status = "pending",
            ConfirmationCode = confirmationCode,
            CreatedAt = appointment.CreatedAt
        };
    }

    public async Task<AvailableSlotsResponse> GetAvailableSlotsAsync(string date, string serviceId, string? staffId)
    {
        var targetDate = DateTimeOffset.Parse(date);
        var bookedSlots = await _context.Appointments
            .Where(a => a.StartTime.Date == targetDate.Date && a.Status != "cancelled")
            .Select(a => a.StartTime.ToString("HH:mm"))
            .ToListAsync();

        var allSlots = new List<string> { "09:00", "10:00", "11:00", "14:00", "15:00", "16:00" };
        var availableSlots = allSlots.Select(time => new TimeSlot
        {
            Time = time,
            Available = !bookedSlots.Contains(time)
        }).ToList();

        return new AvailableSlotsResponse
        {
            Date = date,
            AvailableSlots = availableSlots
        };
    }

    public async Task<BookingDetailsResponse?> GetBookingByIdAsync(string bookingId)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Service)
            .Include(a => a.Pet)
            .ThenInclude(p => p.Owner)
            .ThenInclude(o => o.User)
            .FirstOrDefaultAsync();

        if (appointment == null)
            return null;

        return new BookingDetailsResponse
        {
            BookingId = bookingId,
            Status = appointment.Status,
            Service = appointment.Service?.Name ?? "N/A",
            Date = appointment.StartTime.ToString("yyyy-MM-dd"),
            Time = appointment.StartTime.ToString("HH:mm"),
            PetName = appointment.Pet?.Name ?? "N/A",
            OwnerName = appointment.Pet?.Owner?.User?.DisplayName ?? "N/A"
        };
    }

    public async Task<bool> CancelBookingAsync(string bookingId, string reason, string confirmationCode)
    {
        var appointment = await _context.Appointments.FirstOrDefaultAsync();
        if (appointment == null)
            return false;

        appointment.Status = "cancelled";
        appointment.Notes = $"{appointment.Notes}\nCancellation reason: {reason}";
        await _context.SaveChangesAsync();

        return true;
    }
}
