# Hướng Dẫn Chi Tiết Quản Lý & Cài Đặt Dự Án Petivo

Tài liệu này cung cấp cái nhìn tổng quan về kiến trúc dự án, các tệp tin cần thiết, hướng dẫn cài đặt cho người mới và cách quản lý mã nguồn trên Git.

## 1. Kiến Trúc Dự Án (Architecture)

Dự án được chia làm 3 phần chính chạy song song:

1.  **Backend (.NET 8 API)**: Nằm trong `PetShop/PetShopAPI`. Xử lý nghiệp vụ, quản lý Database (SQL Server), gửi Email, quản lý nội dung Blog/CMS và các dịch vụ chạy ngầm.
2.  **Frontend (React + Vite)**: Nằm trong `PetShop/petshop-client`. Giao diện người dùng sử dụng Tailwind CSS và Framer Motion.
3.  **Payment Service (Node.js)**: Nằm ở thư mục gốc (`server.js`). Hỗ trợ tích hợp thanh toán PayOS.

---

## 2. Danh Sách Các File Không Cần Thiết (Nên Xóa/Bỏ Qua)

Khi chuẩn bị code để upload lên Git, bạn nên xóa hoặc bỏ qua các file sau để dự án "sạch" hơn:

### Trong thư mục `PetShopAPI`:
- **File Log**: `api_log.txt`, `api_log_2.txt`, `api_log_utf8.txt`, ... (Tất cả các file `.txt` sinh ra khi chạy debug).
- **File Lỗi EF**: `ef_error.txt`, `ef_error_utf8.txt`.
- **File SQL fix tạm thời**: `fix_booking_items.sql`, `master_schema_fix.sql`, `pending_migrations.sql`.
- **Thư mục Build**: `bin/`, `obj/`.
- **Thư mục Dependencies**: `node_modules/` (Nếu có lỡ cài vào backend).

### Trong thư mục `petshop-client`:
- **Thư mục Build**: `dist/`.
- **Thư mục Dependencies**: `node_modules/`.

### Tại thư mục gốc:
- `node_modules/`.

---

## 3. Hướng Dẫn Cài Đặt Cho Người Mới

Nếu bạn tải code từ Git về, hãy làm theo các bước sau:

### Bước 1: Chuẩn bị môi trường
- Cài đặt **.NET 8 SDK**.
- Cài đặt **Node.js** (Phiên bản mới nhất).
- Cài đặt **SQL Server** (LocalDB hoặc Express).

### Bước 2: Cài đặt Backend (.NET)
1. Mở terminal tại `PetShop/PetShopAPI`.
2. Mở file `appsettings.json`, chỉnh sửa chuỗi kết nối `DefaultConnection` phù hợp với máy của bạn (thường là `Server=.;Database=PetShopDB;Trusted_Connection=True;`).
3. Chạy lệnh để cập nhật Database:
   ```bash
   dotnet ef database update
   ```
4. Chạy Backend:
   ```bash
   dotnet run
   ```

### Bước 3: Cài đặt Payment Service (Node.js)
1. Mở terminal tại thư mục gốc (`Petivo`).
2. Cài đặt thư viện:
   ```bash
   npm install
   ```
3. Tạo file `.env` (nếu chưa có) và điền các key PayOS: (Thường đã có sẵn trong source nếu bạn không commit file .env)
4. Chạy Payment Service:
   ```bash
   npm run start-payos
   ```

### Bước 4: Cài đặt Frontend (React)
1. Mở terminal tại `PetShop/petshop-client`.
2. Cài đặt thư viện:
   ```bash
   npm install
   ```
3. Chạy Frontend:
   ```bash
   npm run dev
   ```

---

## 4. Quản Lý Git (.gitignore)

Để tránh upload những file rác lên Git, bạn cần tạo file `.gitignore` ở thư mục gốc với nội dung như biểu mẫu chuẩn của .NET và React.

---

## 5. Lưu Ý Quan Trọng
- **Cổng (Ports)**: Backend mặc định chạy cổng `5200`, Frontend cổng `5173`, và Payment Service cổng `5201`.
- **PayOS**: Kiểm tra lại các KEY trong file `.env` ở thư mục gốc nếu gặp lỗi thanh toán.
