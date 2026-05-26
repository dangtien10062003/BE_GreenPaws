# Green Paws Backend API

Backend API cho hệ thống quản lý dịch vụ thú cưng Green Paws, được xây dựng bằng ASP.NET Core 8.0 theo mô hình 3 lớp (3-tier architecture).

## Kiến trúc hệ thống

### Mô hình 3 lớp (3-Tier Architecture)

```
┌─────────────────────────────────────┐
│     GreenPaws.API (Layer 1)         │
│  - Controllers                       │
│  - Middleware                        │
│  - API Configuration                 │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   GreenPaws.Business (Layer 2)      │
│  - Services (Business Logic)        │
│  - DTOs                              │
│  - Validators                        │
│  - AutoMapper Profiles               │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│     GreenPaws.Data (Layer 3)        │
│  - Entities                          │
│  - DbContext                         │
│  - Repositories                      │
│  - Migrations                        │
└─────────────────────────────────────┘
```

## Cấu trúc thư mục

```
GreenPaws/
├── GreenPaws.API/              # Presentation Layer
│   ├── Controllers/            # API Controllers
│   ├── Middleware/             # Custom Middleware
│   ├── Program.cs              # Application Entry Point
│   └── appsettings.json        # Configuration
│
├── GreenPaws.Business/         # Business Logic Layer
│   ├── Services/               # Business Services
│   │   ├── IBookingService.cs
│   │   ├── BookingService.cs
│   │   ├── IServiceService.cs
│   │   └── ServiceService.cs
│   ├── DTOs/                   # Data Transfer Objects
│   │   ├── ApiResponse.cs
│   │   ├── Booking/
│   │   └── Service/
│   └── Validators/             # FluentValidation
│
└── GreenPaws.Data/             # Data Access Layer
    ├── Entities/               # Database Entities
    │   ├── User.cs
    │   ├── Owner.cs
    │   ├── Pet.cs
    │   ├── Appointment.cs
    │   └── ...
    ├── Repositories/           # Repository Pattern
    │   ├── IRepository.cs
    │   └── Repository.cs
    └── GreenPawsDbContext.cs   # EF Core DbContext
```

## Công nghệ sử dụng

- **Framework**: ASP.NET Core 8.0
- **ORM**: Entity Framework Core 8.0
- **Database**: SQL Server
- **Authentication**: JWT Bearer Token
- **Documentation**: Swagger/OpenAPI
- **Validation**: FluentValidation
- **Mapping**: AutoMapper
- **Rate Limiting**: AspNetCoreRateLimit
- **Logging**: Serilog

## Cài đặt và chạy

### Yêu cầu

- .NET 8.0 SDK
- SQL Server 2019+
- Visual Studio 2022 hoặc VS Code

### Bước 1: Clone repository

```bash
git clone <repository-url>
cd GreenPaws
```

### Bước 2: Cấu hình Database

Cập nhật connection string trong `GreenPaws.API/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=GreenPawsDB;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### Bước 3: Chạy SQL Script

Chạy script SQL đã cung cấp để tạo database và tables:

```sql
-- Chạy file database.sql trong SQL Server Management Studio
```

### Bước 4: Restore packages

```bash
dotnet restore
```

### Bước 5: Build solution

```bash
dotnet build
```

### Bước 6: Run API

```bash
cd GreenPaws.API
dotnet run
```

API sẽ chạy tại: `https://localhost:5001` hoặc `http://localhost:5000`

## API Endpoints

### Health Check
- `GET /api/v1/health` - Kiểm tra trạng thái API

### Bookings (Đặt lịch)
- `POST /api/v1/bookings` - Tạo booking mới
- `GET /api/v1/bookings/available-slots` - Lấy thời gian khả dụng
- `GET /api/v1/bookings/{bookingId}` - Lấy chi tiết booking
- `DELETE /api/v1/bookings/{bookingId}` - Hủy booking

### Services (Dịch vụ)
- `GET /api/v1/services` - Lấy danh sách dịch vụ
- `GET /api/v1/services/{serviceId}` - Lấy chi tiết dịch vụ

## Swagger Documentation

Truy cập Swagger UI tại: `https://localhost:5001/swagger`

## Database Schema

Database sử dụng schema `gp` với các bảng chính:

- **Users**: Quản lý người dùng
- **Owners**: Thông tin chủ thú cưng
- **Pets**: Thông tin thú cưng
- **Vets**: Thông tin bác sĩ thú y
- **Clinics**: Thông tin phòng khám
- **Services**: Dịch vụ
- **Appointments**: Lịch hẹn
- **Products**: Sản phẩm
- **Orders**: Đơn hàng
- **Invoices**: Hóa đơn
- **AuditLog**: Nhật ký hệ thống

## Response Format

Tất cả API responses theo format chuẩn:

### Success Response
```json
{
  "success": true,
  "data": { ... }
}
```

### Error Response
```json
{
  "success": false,
  "error": {
    "code": "ERROR_CODE",
    "message": "Error message",
    "details": { ... }
  }
}
```

## Authentication

API sử dụng JWT Bearer Token:

```
Authorization: Bearer {token}
```

## Rate Limiting

- Public APIs: 100 requests/phút/IP
- Authenticated APIs: 1000 requests/phút/user
- Admin APIs: Unlimited

## Development

### Thêm Migration mới

```bash
cd GreenPaws.Data
dotnet ef migrations add MigrationName --startup-project ../GreenPaws.API
dotnet ef database update --startup-project ../GreenPaws.API
```

### Chạy Tests

```bash
dotnet test
```

## Deployment

### Production Configuration

1. Cập nhật `appsettings.Production.json`
2. Thay đổi JWT SecretKey
3. Cấu hình HTTPS
4. Enable logging
5. Configure CORS properly

### Docker Support (Optional)

```dockerfile
# Dockerfile sẽ được thêm sau
```

## Roadmap

### Phase 1 (MVP) ✅
- [x] Booking APIs
- [x] Services APIs
- [x] Health Check

### Phase 2 (Core Features)
- [ ] Staff APIs
- [ ] Gallery APIs
- [ ] Testimonials APIs
- [ ] Pricing APIs
- [ ] FAQ APIs

### Phase 3 (Advanced)
- [ ] Blog APIs
- [ ] Promotions APIs
- [ ] Newsletter APIs
- [ ] Notifications APIs

### Phase 4 (Admin & Analytics)
- [ ] Statistics APIs
- [ ] Admin Dashboard
- [ ] Webhooks

## Contributing

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

Copyright © 2024 Green Paws Development Team

## Contact

- Email: dev@greenpaws.vn
- Documentation: https://docs.greenpaws.vn
- Status Page: https://status.greenpaws.vn
