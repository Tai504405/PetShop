# Hướng dẫn Cấu hình Email cho Petivo

## 1. Cài đặt NuGet Packages

Chạy lệnh sau trong thư mục `PetShopAPI`:

```bash
dotnet add package MailKit
dotnet add package MimeKit
```

## 2. Cấu hình Email Settings

Thêm cấu hình sau vào file `appsettings.json`:

```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUsername": "your-email@gmail.com",
    "SmtpPassword": "your-app-password",
    "FromEmail": "noreply@petshop.com",
    "FromName": "Petivo",
    "EnableSsl": true,
    "FrontendUrl": "http://localhost:5173"
  }
}
```

### Cấu hình Gmail SMTP:

1. Đăng nhập vào Gmail
2. Vào **Settings** > **Security**
3. Bật **2-Step Verification** (nếu chưa bật)
4. Tạo **App Password**:
   - Vào **Google Account** > **Security** > **2-Step Verification** > **App passwords**
   - Chọn app: **Mail**, Device: **Other (Custom name)**
   - Nhập tên: "PetShop API"
   - Copy password được tạo (16 ký tự)
5. Sử dụng password này cho `SmtpPassword`

### Hoặc sử dụng SendGrid (Khuyến nghị cho Production):

```json
{
  "EmailSettings": {
    "Provider": "SendGrid",
    "ApiKey": "your-sendgrid-api-key",
    "FromEmail": "noreply@petshop.com",
    "FromName": "Petivo",
    "FrontendUrl": "http://localhost:5173"
  }
}
```

## 3. Tạo Migration cho Database

Chạy lệnh sau để tạo migration cho field `ReminderSent` và `EmailLogs`:

```bash
dotnet ef migrations add AddEmailFeatures
dotnet ef database update
```

## 4. Kiểm tra Email Service

Sau khi cấu hình, khởi động ứng dụng và kiểm tra:

1. Đăng ký tài khoản mới → Kiểm tra email xác nhận
2. Tạo đơn hàng → Kiểm tra email xác nhận đơn hàng
3. Đặt lịch dịch vụ → Kiểm tra email xác nhận lịch hẹn
4. Cập nhật trạng thái đơn → Kiểm tra email cập nhật

## 5. Troubleshooting

### Email không được gửi:
- Kiểm tra `SmtpUsername` và `SmtpPassword` đúng chưa
- Kiểm tra firewall/antivirus có chặn SMTP port 587 không
- Kiểm tra logs trong console để xem lỗi chi tiết

### Email bị spam:
- Cấu hình SPF/DKIM records cho domain
- Sử dụng SendGrid hoặc email service chuyên nghiệp cho production

## 6. Production Deployment

**Quan trọng**: Không commit `appsettings.json` với thông tin email thật vào Git!

Sử dụng:
- Environment Variables
- Azure Key Vault
- AWS Secrets Manager
- Hoặc các dịch vụ quản lý secrets khác

