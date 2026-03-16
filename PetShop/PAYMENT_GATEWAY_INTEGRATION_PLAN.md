# Kế hoạch tích hợp Payment Gateway cho PetShop

## Tổng quan
Tài liệu này mô tả kế hoạch chi tiết để tích hợp các payment gateway (VNPay, MoMo, Credit Card, Bank Transfer) vào hệ thống PetShop.

## 1. Kiến trúc tổng thể

### 1.1 Flow thanh toán hiện tại (Demo)
```
User Checkout → Lưu order data vào sessionStorage → Redirect đến PaymentDemoPage 
→ User click "Thanh toán thành công" → Tạo đơn hàng → Cập nhật payment status = "Paid"
```

### 1.2 Flow thanh toán với Gateway thật
```
User Checkout → Lưu order data vào sessionStorage → Redirect đến Payment Gateway 
→ User thanh toán trên gateway → Gateway callback → Tạo đơn hàng → Cập nhật payment status = "Paid"
```

## 2. Các Payment Gateway cần tích hợp

### 2.1 VNPay
- **Website**: https://sandbox.vnpayment.vn/
- **Tài liệu**: https://sandbox.vnpayment.vn/apis/
- **Loại**: Redirect-based payment
- **Đặc điểm**:
  - Redirect user đến trang thanh toán VNPay
  - Nhận callback qua URL return
  - Hỗ trợ QR code, thẻ ATM, thẻ quốc tế

### 2.2 MoMo (Momo Wallet)
- **Website**: https://developers.momo.vn/
- **Tài liệu**: https://developers.momo.vn/v3/docs/payment/api/onetime-payment
- **Loại**: Redirect-based payment
- **Đặc điểm**:
  - Redirect user đến app MoMo hoặc web
  - Nhận callback qua IPN (Instant Payment Notification)
  - Hỗ trợ ví MoMo, thẻ ngân hàng

### 2.3 Credit Card (Stripe/PayPal)
- **Stripe**: https://stripe.com/docs
- **PayPal**: https://developer.paypal.com/docs
- **Loại**: API-based payment
- **Đặc điểm**:
  - Có thể tích hợp trực tiếp vào trang (không redirect)
  - Hoặc redirect đến trang thanh toán
  - Hỗ trợ thẻ quốc tế

### 2.4 Bank Transfer (Chuyển khoản ngân hàng)
- **Loại**: Manual payment
- **Đặc điểm**:
  - User chuyển khoản thủ công
  - Admin/Staff xác nhận sau khi kiểm tra
  - Có thể tích hợp API ngân hàng để tự động xác nhận

## 3. Cấu trúc Backend

### 3.1 Models cần thêm

```csharp
// PaymentTransaction.cs
public class PaymentTransaction
{
    public int Id { get; set; }
    public int? OrderId { get; set; }
    public string TransactionId { get; set; } // Transaction ID từ gateway
    public string Gateway { get; set; } // VNPay, MoMo, Stripe, etc.
    public string PaymentMethod { get; set; } // VNPAY, MOMO, CREDIT_CARD, BANK_TRANSFER
    public decimal Amount { get; set; }
    public string Status { get; set; } // Pending, Success, Failed, Cancelled
    public string GatewayResponse { get; set; } // JSON response từ gateway
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? FailureReason { get; set; }
    
    // Navigation
    public Order? Order { get; set; }
}
```

### 3.2 Services cần tạo

#### 3.2.1 IPaymentGatewayService (Interface)
```csharp
public interface IPaymentGatewayService
{
    Task<PaymentRequest> CreatePaymentRequestAsync(Order order, string returnUrl, string cancelUrl);
    Task<PaymentResult> ProcessPaymentCallbackAsync(string gateway, Dictionary<string, string> callbackData);
    Task<PaymentStatus> CheckPaymentStatusAsync(string transactionId);
}
```

#### 3.2.2 VNPayService
```csharp
public class VNPayService : IPaymentGatewayService
{
    // Tạo URL thanh toán VNPay
    // Xử lý callback từ VNPay
    // Verify chữ ký
}
```

#### 3.2.3 MoMoService
```csharp
public class MoMoService : IPaymentGatewayService
{
    // Tạo URL thanh toán MoMo
    // Xử lý IPN callback
    // Verify chữ ký
}
```

### 3.3 Controllers cần tạo/cập nhật

#### 3.3.1 PaymentController.cs
```csharp
[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    // POST: api/payment/create
    // Tạo payment request và redirect URL
    
    // POST: api/payment/callback/vnpay
    // Xử lý callback từ VNPay
    
    // POST: api/payment/callback/momo
    // Xử lý callback từ MoMo
    
    // GET: api/payment/status/{transactionId}
    // Kiểm tra trạng thái thanh toán
}
```

## 4. Cấu trúc Frontend

### 4.1 Services cần tạo

#### 4.1.1 paymentGatewayApi.js
```javascript
// createPaymentRequest(orderData, gateway)
// redirectToPaymentGateway(paymentUrl)
// checkPaymentStatus(transactionId)
```

### 4.2 Pages cần cập nhật

#### 4.2.1 CheckoutPage.jsx
- Thay thế redirect đến PaymentDemoPage bằng redirect đến gateway thật
- Lưu order data vào sessionStorage (đã có)

#### 4.2.2 PaymentCallbackPage.jsx (Mới)
- Xử lý callback từ gateway
- Hiển thị kết quả thanh toán
- Redirect đến trang phù hợp

## 5. Quy trình triển khai

### Phase 1: Setup và Testing (1-2 tuần)
1. **Đăng ký tài khoản test**
   - VNPay Sandbox
   - MoMo Sandbox
   - Stripe Test Mode

2. **Cấu hình Backend**
   - Tạo PaymentTransaction model
   - Tạo IPaymentGatewayService interface
   - Cấu hình appsettings.json với API keys

3. **Tạo VNPayService (ưu tiên)**
   - Implement CreatePaymentRequestAsync
   - Implement ProcessPaymentCallbackAsync
   - Test với sandbox

4. **Tạo PaymentController**
   - Endpoint tạo payment request
   - Endpoint xử lý callback
   - Endpoint kiểm tra trạng thái

5. **Cập nhật Frontend**
   - Tạo paymentGatewayApi.js
   - Cập nhật CheckoutPage để redirect đến gateway
   - Tạo PaymentCallbackPage

### Phase 2: Tích hợp Gateway đầu tiên - VNPay (1 tuần)
1. **Backend**
   - Hoàn thiện VNPayService
   - Xử lý callback và verify chữ ký
   - Tạo đơn hàng sau khi thanh toán thành công
   - Gửi email xác nhận

2. **Frontend**
   - Tích hợp redirect đến VNPay
   - Xử lý callback page
   - Test flow hoàn chỉnh

3. **Testing**
   - Test với sandbox
   - Test các trường hợp: success, failed, cancelled
   - Test timeout và retry

### Phase 3: Tích hợp MoMo (1 tuần)
1. Tương tự Phase 2 nhưng cho MoMo
2. Xử lý IPN callback
3. Test và verify

### Phase 4: Tích hợp Credit Card (Stripe) (1-2 tuần)
1. Tích hợp Stripe Elements (nếu muốn thanh toán trực tiếp trên trang)
2. Hoặc redirect đến Stripe Checkout
3. Xử lý webhook từ Stripe

### Phase 5: Bank Transfer (Manual) (3-5 ngày)
1. Tạo UI cho admin/staff để xác nhận chuyển khoản
2. Upload ảnh chứng từ
3. Xác nhận và cập nhật payment status

### Phase 6: Production và Monitoring (1 tuần)
1. Chuyển sang production API keys
2. Setup monitoring và logging
3. Tạo dashboard theo dõi transactions
4. Document cho team

## 6. Security Considerations

### 6.1 Bảo mật thông tin
- **API Keys**: Lưu trong appsettings.json (không commit vào git)
- **Secret Keys**: Sử dụng Azure Key Vault hoặc tương tự
- **HTTPS**: Bắt buộc cho tất cả payment endpoints

### 6.2 Verify Callback
- **Chữ ký**: Verify chữ ký từ gateway trước khi xử lý
- **Idempotency**: Tránh xử lý callback trùng lặp
- **Timeout**: Xử lý timeout và retry logic

### 6.3 Data Protection
- **PCI DSS**: Nếu lưu thông tin thẻ, cần tuân thủ PCI DSS
- **Encryption**: Mã hóa dữ liệu nhạy cảm
- **Logging**: Không log thông tin thẻ hoặc CVV

## 7. Error Handling

### 7.1 Các trường hợp lỗi
- Payment failed
- Payment timeout
- Gateway unavailable
- Invalid callback data
- Duplicate transaction

### 7.2 Xử lý lỗi
- Log chi tiết lỗi
- Thông báo user rõ ràng
- Retry logic cho transient errors
- Fallback options

## 8. Testing Strategy

### 8.1 Unit Tests
- Test các service methods
- Test callback verification
- Test error handling

### 8.2 Integration Tests
- Test với sandbox của từng gateway
- Test full payment flow
- Test các edge cases

### 8.3 User Acceptance Testing
- Test với real users
- Test trên mobile và desktop
- Test các payment methods khác nhau

## 9. Monitoring và Analytics

### 9.1 Metrics cần theo dõi
- Số lượng transactions
- Tỷ lệ thành công/thất bại
- Thời gian xử lý
- Lỗi theo gateway

### 9.2 Logging
- Log tất cả payment requests
- Log callbacks từ gateway
- Log errors và exceptions

## 10. Documentation

### 10.1 Technical Documentation
- API documentation
- Integration guide cho từng gateway
- Error codes và messages

### 10.2 User Documentation
- Hướng dẫn thanh toán cho user
- FAQ về payment
- Troubleshooting guide

## 11. Timeline tổng thể

- **Week 1-2**: Setup và VNPay integration
- **Week 3**: MoMo integration
- **Week 4-5**: Credit Card (Stripe) integration
- **Week 6**: Bank Transfer và testing
- **Week 7**: Production deployment và monitoring

**Tổng thời gian ước tính: 6-7 tuần**

## 12. Resources

### 12.1 Documentation Links
- VNPay: https://sandbox.vnpayment.vn/apis/
- MoMo: https://developers.momo.vn/v3/docs
- Stripe: https://stripe.com/docs
- PayPal: https://developer.paypal.com/docs

### 12.2 Tools
- Postman collections cho testing
- Webhook testing tools (ngrok, webhook.site)
- Payment gateway simulators

## 13. Next Steps

1. **Ngay lập tức**:
   - Đăng ký tài khoản test cho VNPay và MoMo
   - Tạo PaymentTransaction model
   - Setup cấu hình trong appsettings.json

2. **Tuần 1**:
   - Implement VNPayService
   - Tạo PaymentController
   - Test với VNPay sandbox

3. **Tuần 2**:
   - Hoàn thiện VNPay integration
   - Bắt đầu MoMo integration

4. **Tiếp theo**:
   - Theo timeline ở trên

---

**Lưu ý**: Kế hoạch này có thể điều chỉnh dựa trên yêu cầu cụ thể và tài nguyên có sẵn.

