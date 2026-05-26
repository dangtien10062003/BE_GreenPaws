-- Seed data for Green Paws Database
USE Green_Paws;
GO

-- Insert Services
SET IDENTITY_INSERT gp.Services ON;

INSERT INTO gp.Services (service_id, name, description, duration_minutes, price, is_active)
VALUES 
(1, N'Grooming & Vệ sinh', N'Dịch vụ làm đẹp và vệ sinh chuyên nghiệp cho thú cưng', 60, 300000, 1),
(2, N'Spa & Massage', N'Spa thư giãn và massage cho thú cưng', 90, 500000, 1),
(3, N'Huấn luyện cơ bản', N'Huấn luyện các kỹ năng cơ bản cho thú cưng', 120, 800000, 1),
(4, N'Khách sạn thú cưng', N'Dịch vụ lưu trú cho thú cưng', 1440, 200000, 1);

SET IDENTITY_INSERT gp.Services OFF;

-- Insert Clinics
SET IDENTITY_INSERT gp.Clinics ON;

INSERT INTO gp.Clinics (clinic_id, name, address, phone, email, is_active)
VALUES 
(1, N'Green Paws - Chi nhánh Quận 1', N'123 Nguyễn Huệ, Quận 1, TP.HCM', '0281234567', 'q1@greenpaws.vn', 1),
(2, N'Green Paws - Chi nhánh Quận 3', N'456 Võ Văn Tần, Quận 3, TP.HCM', '0281234568', 'q3@greenpaws.vn', 1);

SET IDENTITY_INSERT gp.Clinics OFF;

-- Insert Users (Staff/Vets and Customers)
SET IDENTITY_INSERT gp.Users ON;

INSERT INTO gp.Users (user_id, email, display_name, phone, role, is_active, created_at)
VALUES 
(1, 'vet1@greenpaws.vn', N'Bác sĩ Nguyễn Thị Lan', '0901234567', 'vet', 1, SYSUTCDATETIME()),
(2, 'vet2@greenpaws.vn', N'Bác sĩ Trần Văn Minh', '0901234568', 'vet', 1, SYSUTCDATETIME()),
(3, 'customer1@example.com', N'Nguyễn Văn A', '0912345678', 'customer', 1, SYSUTCDATETIME()),
(4, 'customer2@example.com', N'Trần Thị B', '0923456789', 'customer', 1, SYSUTCDATETIME()),
(5, 'customer3@example.com', N'Lê Văn C', '0934567890', 'customer', 1, SYSUTCDATETIME());

SET IDENTITY_INSERT gp.Users OFF;

-- Insert Vets
SET IDENTITY_INSERT gp.Vets ON;

INSERT INTO gp.Vets (vet_id, user_id, license_number, specialties, is_active, created_at)
VALUES 
(1, 1, 'VET001', N'Chuyên gia chăm sóc chó, mèo', 1, SYSUTCDATETIME()),
(2, 2, 'VET002', N'Chuyên gia huấn luyện thú cưng', 1, SYSUTCDATETIME());

SET IDENTITY_INSERT gp.Vets OFF;

-- Insert Owners
SET IDENTITY_INSERT gp.Owners ON;

INSERT INTO gp.Owners (owner_id, user_id, address, city, state, postal_code, created_at)
VALUES 
(1, 3, N'789 Lê Lợi', N'TP.HCM', N'Hồ Chí Minh', '700000', SYSUTCDATETIME()),
(2, 4, N'321 Hai Bà Trưng', N'TP.HCM', N'Hồ Chí Minh', '700000', SYSUTCDATETIME()),
(3, 5, N'654 Trần Hưng Đạo', N'TP.HCM', N'Hồ Chí Minh', '700000', SYSUTCDATETIME());

SET IDENTITY_INSERT gp.Owners OFF;

-- Insert Pets
SET IDENTITY_INSERT gp.Pets ON;

INSERT INTO gp.Pets (pet_id, owner_id, name, species, breed, sex, birth_date, is_active, created_at)
VALUES 
(1, 1, N'Bông', N'Dog', N'Poodle', 'F', '2023-01-15', 1, SYSUTCDATETIME()),
(2, 1, N'Miu', N'Cat', N'Persian', 'M', '2022-06-20', 1, SYSUTCDATETIME()),
(3, 2, N'Lucky', N'Dog', N'Golden Retriever', 'M', '2021-03-10', 1, SYSUTCDATETIME()),
(4, 3, N'Kitty', N'Cat', N'British Shorthair', 'F', '2023-08-05', 1, SYSUTCDATETIME());

SET IDENTITY_INSERT gp.Pets OFF;

-- Insert Appointments (Sample bookings)
SET IDENTITY_INSERT gp.Appointments ON;

INSERT INTO gp.Appointments (appointment_id, pet_id, clinic_id, vet_id, service_id, start_time, end_time, status, notes, created_by_user_id, created_at)
VALUES 
(1, 1, 1, 1, 1, '2026-05-15 09:00:00 +07:00', '2026-05-15 10:00:00 +07:00', 'confirmed', N'Bé rất ngoan', 3, SYSUTCDATETIME()),
(2, 2, 1, 1, 2, '2026-05-16 14:00:00 +07:00', '2026-05-16 15:30:00 +07:00', 'pending', N'Mèo hơi nhút nhát', 3, SYSUTCDATETIME()),
(3, 3, 2, 2, 3, '2026-05-17 10:00:00 +07:00', '2026-05-17 12:00:00 +07:00', 'confirmed', N'Cần huấn luyện cơ bản', 4, SYSUTCDATETIME());

SET IDENTITY_INSERT gp.Appointments OFF;

-- Insert Products
SET IDENTITY_INSERT gp.Products ON;

INSERT INTO gp.Products (product_id, sku, name, description, price, weight_grams, is_active, created_at)
VALUES 
(1, 'FOOD-001', N'Thức ăn cho chó Royal Canin 5kg', N'Thức ăn dinh dưỡng cao cấp cho chó', 450000, 5000, 1, SYSUTCDATETIME()),
(2, 'FOOD-002', N'Thức ăn cho mèo Whiskas 1kg', N'Thức ăn cho mèo trưởng thành', 120000, 1000, 1, SYSUTCDATETIME()),
(3, 'TOY-001', N'Đồ chơi bóng cao su', N'Đồ chơi an toàn cho thú cưng', 50000, 200, 1, SYSUTCDATETIME()),
(4, 'ACC-001', N'Vòng cổ chó có đèn LED', N'Vòng cổ an toàn ban đêm', 150000, 100, 1, SYSUTCDATETIME());

SET IDENTITY_INSERT gp.Products OFF;

-- Insert Suppliers
SET IDENTITY_INSERT gp.Suppliers ON;

INSERT INTO gp.Suppliers (supplier_id, name, contact_name, phone, email, address)
VALUES 
(1, N'Công ty TNHH Thức ăn thú cưng Việt Nam', N'Nguyễn Văn D', '0945678901', 'supplier1@example.com', N'123 Đường ABC, Quận 1, TP.HCM'),
(2, N'Nhà phân phối đồ chơi Pet Toys', N'Trần Thị E', '0956789012', 'supplier2@example.com', N'456 Đường XYZ, Quận 3, TP.HCM');

SET IDENTITY_INSERT gp.Suppliers OFF;

-- Insert Inventory
SET IDENTITY_INSERT gp.Inventory ON;

INSERT INTO gp.Inventory (inventory_id, product_id, supplier_id, quantity, reorder_level, last_received_at)
VALUES 
(1, 1, 1, 50, 10, SYSUTCDATETIME()),
(2, 2, 1, 100, 20, SYSUTCDATETIME()),
(3, 3, 2, 200, 50, SYSUTCDATETIME()),
(4, 4, 2, 80, 15, SYSUTCDATETIME());

SET IDENTITY_INSERT gp.Inventory OFF;

PRINT '=== Seed data inserted successfully! ===';
PRINT '';
PRINT 'Summary:';
PRINT '- Services: 4';
PRINT '- Clinics: 2';
PRINT '- Users: 5 (2 vets, 3 customers)';
PRINT '- Vets: 2';
PRINT '- Owners: 3';
PRINT '- Pets: 4';
PRINT '- Appointments: 3';
PRINT '- Products: 4';
PRINT '- Suppliers: 2';
PRINT '- Inventory: 4';
PRINT '';
PRINT 'You can now test the booking API!';
GO
