# 🐾 Petivo - Nền Tảng Thương Mại Điện Tử & Dịch Vụ Thú Cưng

**Petivo** là một giải pháp quản lý toàn diện cho cửa hàng thú cưng, từ việc bán sản phẩm phụ kiện đến quản lý dịch vụ chăm sóc (grooming, spa, lưu trú). Dự án được thiết kế với kiến trúc hiện đại, hiệu năng cao và tích hợp thanh toán trực tuyến.

---

## 🚀 Tính Năng Chính

### 🛒 Quản Lý Cửa Hàng (E-commerce)
- **Danh mục sản phẩm**: Quản lý đa dạng phụ kiện, thức ăn, vật dụng thú cưng.
- **Giỏ hàng & Thanh toán**: Quy trình mua hàng tối ưu, hỗ trợ thanh toán qua **PayOS**.
- **Quản lý đơn hàng**: Theo dõi trạng thái đơn hàng (Chờ xử lý, Đang giao, Hoàn thành).

### 📰 Tin Tức & Blog (CMS)
- **Quản lý bài viết**: Hệ thống viết blog/tin tức mạnh mẽ dành cho Admin.
- **Trình soạn thảo Rich Text**: Tích hợp **TinyMCE** giúp soạn thảo nội dung chuyên nghiệp với hình ảnh và định dạng văn bản.
- **Tối ưu SEO**: Tự động tạo Slug thân thiện với công cụ tìm kiếm cho từng bài viết.
- **Phân loại (Tags)**: Gắn thẻ cho bài viết để khách hàng dễ dàng tìm kiếm theo chủ đề.

### 💬 Hệ Thống Hỗ Trợ & Marketing
- **Live Chat**: Tích hợp hệ thống chat trực tuyến giúp hỗ trợ khách hàng kịp thời.
- **Newsletter**: Đăng ký nhận bản tin khuyến mãi qua email.
- **Khuyến mãi (Promotions)**: Quản lý mã giảm giá (Coupon) linh hoạt cho các chiến dịch marketing.
- **Yêu thích (Wishlist)**: Khách hàng có thể lưu lại sản phẩm yêu thích để mua sau.

### ✂️ Quản Lý Dịch Vụ (Service Booking)
- **Đặt lịch chuyên nghiệp**: Khách hàng có thể đặt nhiều dịch vụ cùng lúc.
- **Nhắc lịch tự động**: Hệ thống background service tự động gửi email nhắc lịch cho khách hàng.
- **Phân công nhân sự**: Quản lý đội ngũ nhân viên thực hiện dịch vụ.

### 👥 Quản Lý Người Dùng & Hệ Thống
- **Phân quyền (RBAC)**: Admin (Quản trị), SaleStaff (Bán hàng), ServiceStaff (Dịch vụ) và Khách hàng.
- **Hệ thống Email**: Gửi xác nhận đơn hàng, hóa đơn và nhắc lịch tự động.

---

## 🛠 Công Nghệ Sử Dụng

### Backend
- **Framework**: .NET 8 Web API
- **ORM**: Entity Framework Core
- **Database**: Microsoft SQL Server
- **Security**: ASP.NET Core Identity & JWT Authentication
- **Background Jobs**: Hosted Services (Booking Reminder)

### Frontend
- **Framework**: React.js (Vite)
- **Styling**: Tailwind CSS & Headless UI
- **Animations**: Framer Motion
- **State Management**: Axios & React Context

### Payment Gateway
- **Node.js**: PayOS integration service.

---

## 📁 Cấu Trúc Thư Mục

- `PetShop/PetShopAPI`: Mã nguồn Backend (.NET).
- `PetShop/petshop-client`: Mã nguồn Frontend (React).
- `server.js`: Dịch vụ trung gian xử lý thanh toán PayOS (Node.js).
- `HUONG_DAN_DU_AN.md`: Hướng dẫn cài đặt chi tiết từng bước.

---

## 🛠 Hướng Dẫn Nhanh (Quick Start)

1. **Backend**: Di chuyển vào `PetShopAPI`, cấu hình `appsettings.json` và chạy `dotnet run`.
2. **Payment Hub**: Chạy `npm install` và `npm run start-payos` tại thư mục gốc.
3. **Frontend**: Di chuyển vào `petshop-client`, chạy `npm install` và `npm run dev`.

> [!TIP]
> Để xem hướng dẫn cài đặt chi tiết cho người mới, vui lòng đọc [HUONG_DAN_DU_AN.md](./HUONG_DAN_DU_AN.md).

---

## 📄 Bản Quyền
Dự án được phát triển cho mục đích quản lý cửa hàng thú cưng chuyên nghiệp.
