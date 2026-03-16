# Kế hoạch Triển khai Hệ thống Email

## Tổng quan
Triển khai hệ thống gửi email thật để thông báo và xác nhận các hoạt động quan trọng trong hệ thống PetShop.

---

## 1. Cấu hình Email Service

### 1.1. Lựa chọn Email Service Provider
**Khuyến nghị:**
- **SMTP Server**: Gmail SMTP, SendGrid, Mailgun, hoặc AWS SES
- **Backend**: Sử dụng thư viện .NET như `MailKit` hoặc `SendGrid`

### 1.2. Cấu hình trong Backend
**File: `appsettings.json`**
```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUsername": "your-email@gmail.com",
    "SmtpPassword": "your-app-password",
    "FromEmail": "noreply@petshop.com",
    "FromName": "PetShop",
    "EnableSsl": true
  }
}
```

**Hoặc sử dụng SendGrid:**
```json
{
  "EmailSettings": {
    "Provider": "SendGrid",
    "ApiKey": "your-sendgrid-api-key",
    "FromEmail": "noreply@petshop.com",
    "FromName": "PetShop"
  }
}
```

---

## 2. Cấu trúc Database

### 2.1. Cập nhật User Model
**File: `PetShopAPI/Models/User.cs`**
```csharp
public class User
{
    // ... existing fields ...
    public string Email { get; set; }
    public bool EmailVerified { get; set; } = false;
    public DateTime? EmailVerifiedAt { get; set; }
    public string EmailVerificationToken { get; set; }
}
```

### 2.2. Tạo Email Log Table (Optional - để tracking)
**File: `PetShopAPI/Models/EmailLog.cs`**
```csharp
public class EmailLog
{
    public int Id { get; set; }
    public string ToEmail { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public string EmailType { get; set; } // AccountConfirmation, BookingConfirmation, etc.
    public bool IsSent { get; set; }
    public string ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SentAt { get; set; }
}
```

---

## 3. Email Service Implementation

### 3.1. Tạo Email Service Interface
**File: `PetShopAPI/Services/IEmailService.cs`**
```csharp
public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true);
    Task SendAccountConfirmationEmailAsync(User user, string confirmationToken);
    Task SendBookingConfirmationEmailAsync(ServiceBooking booking);
    Task SendBookingCancellationEmailAsync(ServiceBooking booking);
    Task SendOrderConfirmationEmailAsync(Order order);
    Task SendOrderStatusUpdateEmailAsync(Order order, string newStatus);
    Task SendBookingReminderEmailAsync(ServiceBooking booking);
}
```

### 3.2. Implement Email Service
**File: `PetShopAPI/Services/EmailService.cs`**
```csharp
public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
    {
        _emailSettings = emailSettings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
    {
        try
        {
            // Implementation using MailKit or SendGrid
            // ... email sending logic ...
            
            _logger.LogInformation($"Email sent to {toEmail}: {subject}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to send email to {toEmail}");
            throw;
        }
    }

    // Implement other methods...
}
```

---

## 4. Email Templates

### 4.1. Tạo Email Template Service
**File: `PetShopAPI/Services/EmailTemplateService.cs`**
```csharp
public class EmailTemplateService
{
    public string GetAccountConfirmationTemplate(User user, string confirmationLink)
    {
        return $@"
            <html>
            <body>
                <h2>Chào mừng đến với PetShop!</h2>
                <p>Xin chào {user.Profile?.FullName ?? user.Username},</p>
                <p>Cảm ơn bạn đã đăng ký tài khoản tại PetShop.</p>
                <p>Vui lòng xác nhận email của bạn bằng cách click vào link sau:</p>
                <a href='{confirmationLink}'>Xác nhận Email</a>
                <p>Link này sẽ hết hạn sau 24 giờ.</p>
            </body>
            </html>
        ";
    }

    public string GetBookingConfirmationTemplate(ServiceBooking booking)
    {
        // Template for booking confirmation
    }

    // Other template methods...
}
```

---

## 5. Triển khai các Email Scenarios

### 5.1. Email xác nhận khi tạo tài khoản
**File: `PetShopAPI/Controllers/AuthController.cs`**
```csharp
[HttpPost("register")]
public async Task<IActionResult> Register([FromBody] RegisterDto dto)
{
    // ... existing registration logic ...
    
    // Generate email verification token
    var token = GenerateEmailVerificationToken(user);
    user.EmailVerificationToken = token;
    
    // Send confirmation email
    var confirmationLink = $"{_configuration["FrontendUrl"]}/verify-email?token={token}";
    await _emailService.SendAccountConfirmationEmailAsync(user, confirmationLink);
    
    // ... rest of registration ...
}
```

### 5.2. Email khi đặt lịch dịch vụ thành công
**File: `PetShopAPI/Controllers/ServiceBookingController.cs`**
```csharp
[HttpPost]
public async Task<IActionResult> CreateBooking([FromBody] CreateServiceBookingDto dto)
{
    // ... existing booking creation logic ...
    
    var booking = new ServiceBooking { /* ... */ };
    await _context.SaveChangesAsync();
    
    // Send confirmation email
    await _emailService.SendBookingConfirmationEmailAsync(booking);
    
    return Ok(booking);
}
```

### 5.3. Email khi hủy lịch dịch vụ
**File: `PetShopAPI/Controllers/ServiceBookingController.cs`**
```csharp
[HttpPut("{id}/cancel")]
public async Task<IActionResult> CancelBooking(int id)
{
    var booking = await _context.ServiceBookings.FindAsync(id);
    booking.Status = "Cancelled";
    await _context.SaveChangesAsync();
    
    // Send cancellation email
    await _emailService.SendBookingCancellationEmailAsync(booking);
    
    return Ok();
}
```

### 5.4. Email khi đặt đơn online thành công
**File: `PetShopAPI/Controllers/OrderController.cs`**
```csharp
[HttpPost]
public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
{
    // ... existing order creation logic ...
    
    var order = new Order { /* ... */ };
    await _context.SaveChangesAsync();
    
    // Send confirmation email
    await _emailService.SendOrderConfirmationEmailAsync(order);
    
    return Ok(order);
}
```

### 5.5. Email khi trạng thái đơn thay đổi
**File: `PetShopAPI/Controllers/OrderController.cs`**
```csharp
[HttpPut("{id}/status")]
public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
{
    var order = await _context.Orders.FindAsync(id);
    var oldStatus = order.Status;
    order.Status = dto.Status;
    await _context.SaveChangesAsync();
    
    // Send status update email if status is Completed or Cancelled
    if (dto.Status == "Completed" || dto.Status == "Cancelled")
    {
        await _emailService.SendOrderStatusUpdateEmailAsync(order, dto.Status);
    }
    
    return Ok(order);
}
```

### 5.6. Email nhắc nhở lịch hẹn (2 giờ trước)
**File: `PetShopAPI/Services/BookingReminderService.cs`**
```csharp
public class BookingReminderService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Check every 30 minutes
            await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            
            var now = DateTime.Now;
            var reminderTime = now.AddHours(2);
            
            // Find bookings that start in 2 hours and haven't been reminded
            var bookings = await _context.ServiceBookings
                .Where(b => b.StartTime >= reminderTime.AddMinutes(-15) 
                         && b.StartTime <= reminderTime.AddMinutes(15)
                         && b.Status != "Cancelled"
                         && !b.ReminderSent)
                .ToListAsync();
            
            foreach (var booking in bookings)
            {
                await _emailService.SendBookingReminderEmailAsync(booking);
                booking.ReminderSent = true;
            }
            
            await _context.SaveChangesAsync();
        }
    }
}
```

**Register Background Service:**
```csharp
// In Program.cs or Startup.cs
services.AddHostedService<BookingReminderService>();
```

---

## 6. Frontend Integration

### 6.1. Email Verification Page
**File: `petshop-client/src/pages/VerifyEmailPage.jsx`**
```jsx
export default function VerifyEmailPage() {
    const [token] = useSearchParams();
    const [status, setStatus] = useState('verifying');
    
    useEffect(() => {
        verifyEmail(token);
    }, [token]);
    
    const verifyEmail = async (token) => {
        try {
            await apiClient.post('/auth/verify-email', { token });
            setStatus('success');
        } catch (error) {
            setStatus('error');
        }
    };
    
    // Render UI...
}
```

### 6.2. Update Registration Form
**File: `petshop-client/src/pages/RegisterPage.jsx`**
- Thêm field email vào form đăng ký
- Hiển thị thông báo sau khi đăng ký: "Vui lòng kiểm tra email để xác nhận tài khoản"

---

## 7. Testing Checklist

### 7.1. Email Functionality Tests
- [ ] Email xác nhận tài khoản được gửi khi đăng ký
- [ ] Link xác nhận email hoạt động đúng
- [ ] Email đặt lịch dịch vụ được gửi (online)
- [ ] Email đặt lịch dịch vụ được gửi (walk-in/POS)
- [ ] Email hủy lịch dịch vụ được gửi
- [ ] Email đặt đơn online được gửi
- [ ] Email cập nhật trạng thái đơn (Hoàn thành) được gửi
- [ ] Email cập nhật trạng thái đơn (Hủy) được gửi
- [ ] Email nhắc nhở lịch hẹn được gửi đúng 2 giờ trước

### 7.2. Email Content Tests
- [ ] Nội dung email đúng format HTML
- [ ] Thông tin đơn hàng/lịch hẹn chính xác
- [ ] Link trong email hoạt động
- [ ] Email responsive trên mobile

---

## 8. Deployment Steps

### 8.1. Backend
1. Cài đặt NuGet packages:
   ```bash
   dotnet add package MailKit
   dotnet add package MimeKit
   ```
   Hoặc:
   ```bash
   dotnet add package SendGrid
   ```

2. Cấu hình email settings trong `appsettings.json` hoặc Environment Variables

3. Register Email Service:
   ```csharp
   services.Configure<EmailSettings>(Configuration.GetSection("EmailSettings"));
   services.AddScoped<IEmailService, EmailService>();
   services.AddScoped<EmailTemplateService>();
   ```

4. Deploy và test

### 8.2. Frontend
1. Tạo VerifyEmailPage
2. Thêm route: `/verify-email`
3. Update registration form
4. Deploy

---

## 9. Security Considerations

1. **Email Verification Token**: Sử dụng cryptographically secure random token
2. **Token Expiration**: Token xác nhận email hết hạn sau 24 giờ
3. **Rate Limiting**: Giới hạn số lượng email gửi trong một khoảng thời gian
4. **Email Validation**: Validate email format trước khi gửi
5. **SPF/DKIM Records**: Cấu hình DNS records để tránh email bị spam

---

## 10. Monitoring & Logging

1. **Email Logging**: Log tất cả email đã gửi vào database
2. **Error Tracking**: Track và log lỗi khi gửi email
3. **Email Delivery Status**: Monitor delivery rate
4. **Alert System**: Alert khi email service down

---

## 11. Future Enhancements

1. **Email Preferences**: Cho phép user tùy chọn loại email muốn nhận
2. **Email Unsubscribe**: Link unsubscribe trong mỗi email
3. **Email Templates Management**: Admin có thể chỉnh sửa email templates
4. **Multi-language Support**: Email đa ngôn ngữ
5. **Email Scheduling**: Lên lịch gửi email
6. **Email Analytics**: Thống kê email đã gửi, opened rate, click rate

---

## 12. Estimated Timeline

- **Week 1**: Setup email service, implement basic email sending
- **Week 2**: Implement all email scenarios, create templates
- **Week 3**: Testing, bug fixes, frontend integration
- **Week 4**: Background service for reminders, deployment, monitoring

**Total: ~4 weeks**

---

## 13. Resources

- [MailKit Documentation](https://github.com/jstedfast/MailKit)
- [SendGrid .NET SDK](https://github.com/sendgrid/sendgrid-csharp)
- [ASP.NET Core Background Services](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services)

