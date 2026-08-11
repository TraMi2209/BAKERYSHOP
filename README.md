# 🍰 Website Bán Bánh Bakery Shop 
---

## 📖 Tổng Quan Dự Án (Overview)
Dự án **Bakery Shop** là một hệ thống website thương mại điện tử hoàn chỉnh chuyên cung cấp các sản phẩm bánh ngọt và bánh sinh nhật. 
Mục tiêu cốt lõi của dự án không chỉ dừng lại ở việc xây dựng một trang web bán hàng đầy đủ tính năng (giỏ hàng, thanh toán trực tuyến, quản lý đơn hàng), mà còn đi sâu vào việc nghiên cứu và áp dụng chuẩn mực **10 Mẫu thiết kế phần mềm (Design Patterns)**. Việc áp dụng các mẫu thiết kế này giúp hệ thống xử lý các nghiệp vụ phức tạp một cách tối ưu, giảm thiểu sự phụ thuộc (loose coupling), dễ dàng bảo trì và có khả năng mở rộng cao.

## 🛠 Công Nghệ & Nền Tảng
* **Ngôn ngữ:** C#
* **Framework:** ASP.NET Core
* **Cơ sở dữ liệu:** Microsoft SQL Server
* **Dịch vụ tích hợp (Third-party APIs):** Cloudinary (Lưu trữ ảnh), VNPay (Cổng thanh toán), SePay (Xác nhận chuyển khoản tự động), Gemini AI (Trợ lý ảo tư vấn).

## 🗂 Cấu Trúc Mã Nguồn (Folder Structure)
Dự án được tổ chức theo kiến trúc sạch, phân tách rõ ràng các Pattern được sử dụng trong thư mục `Services/Patterns/`:
```text
Services/Patterns/
├── Strategy/     # Xử lý tính toán giảm giá (Discount) và thanh toán (Payment)
├── Factory/      # Khởi tạo động các Chiến lược Thanh toán và Khuyến mãi
├── State/        # Quản lý vòng đời trạng thái Đơn hàng (Pending, Paid, Shipping, Completed, Cancelled)
├── Adapter/      # Thích nghi và tích hợp với dịch vụ Webhook của SePay
├── Repository/   # Mẫu Kho chứa & Đơn vị công việc (Unit of Work) cho truy xuất CSDL
├── Builder/      # Khởi tạo các đối tượng truy vấn hoặc báo cáo phức tạp
├── Decorator/    # Mở rộng linh hoạt tính năng thông báo/dịch vụ
├── Facade/       # Mặt tiền điều phối các hệ thống con (Inventory, Payment, Invoice, Notification)
├── Observer/     # Cơ chế phát thông báo sự kiện (Event Subscriptions)
└── Singleton/    # Quản lý khởi tạo cấu hình hệ thống duy nhất
```

## 💻 Giao Diện Hệ Thống (User Interface)
Giao diện được thiết kế mang tính thẩm mỹ cao, thân thiện với người dùng, tối ưu trải nghiệm (UX/UI) trên cả hai phân hệ:
* **Phân hệ Khách hàng (Client):** Trang chủ, Trang Sản phẩm, Chi tiết sản phẩm, Giỏ hàng, Thanh toán, Lịch sử mua hàng, Đánh giá, Mã giảm giá & Mini game (Vòng quay may mắn), Chatbot AI tư vấn, Trang Thương hiệu.
* **Phân hệ Quản trị (Admin):** Dashboard Thống kê doanh thu, Quản lý Sản phẩm, Quản lý Loại bánh, Quản lý Thương hiệu, Quản lý Nhà cung cấp, Quản lý Khuyến mãi, Quản lý Đánh giá, Quản lý Đơn hàng, Nhập hàng, Quản lý Tài khoản, Quản lý Minigame.

## ✨ Tính Năng Chi Tiết (Features)
Hệ thống bao gồm các chức năng đáp ứng đầy đủ quy trình nghiệp vụ của một cửa hàng bánh ngọt:

### 🛒 Dành cho Khách hàng
**Xác thực & Bảo mật:** Đăng ký, Đăng nhập, Đăng xuất, Quản lý hồ sơ cá nhân.
<img width="1917" height="910" alt="image" src="https://github.com/user-attachments/assets/28f881bb-1c92-4856-89bf-2f29c6f9edca" />
**Khám phá sản phẩm:** Xem danh sách, lọc và tìm kiếm bánh theo tên hoặc danh mục.
<img width="1907" height="912" alt="image" src="https://github.com/user-attachments/assets/728b6377-f363-405a-a7b6-215ffa181d66" />
**Tương tác & Mua sắm:** 
  * Quản lý Giỏ hàng (Thêm, sửa, xóa sản phẩm).
  <img width="1907" height="905" alt="image" src="https://github.com/user-attachments/assets/df20edbb-3cb0-4626-ac43-4cef3e6a68e3" />
  * Đặt hàng và Thanh toán đa kênh (Thanh toán khi nhận hàng - COD, Chuyển khoản QR/Webhook qua SePay, Cổng thanh toán VNPay).
  <img width="1916" height="908" alt="image" src="https://github.com/user-attachments/assets/2a976e32-7a13-4a4b-b903-b7c5ada26a98" />
  * Đánh giá và bình luận sản phẩm sau khi mua.
  <img width="1916" height="917" alt="image" src="https://github.com/user-attachments/assets/49ae0f04-0c01-468c-b8cb-839b66be6878" />
 **Tiện ích mở rộng:** 
  * Trợ lý ảo
  **Gemini AI** hỗ trợ tư vấn chọn bánh 24/7.
  * Tham gia Mini game (Vòng quay may mắn) để nhận mã giảm giá.
  * Gửi liên hệ, phản hồi hoặc yêu cầu đặt bánh theo thiết kế riêng.

### ⚙️ Dành cho Quản trị viên & Nhân viên (Admin/Staff)
**Quản lý Bán hàng:
   ** Xem danh sách đơn hàng, Cập nhật trạng thái vòng đời đơn hàng (áp dụng State Pattern).
   <img width="1917" height="908" alt="image" src="https://github.com/user-attachments/assets/522dbb6d-cb41-4511-94f1-19c70ed1a33f" />
**Quản lý Danh mục:
  ** Thêm, Sửa, Xóa thông tin Sản phẩm, Loại bánh, Thương hiệu (hình ảnh lưu trữ an toàn trên Cloudinary).
  <img width="1916" height="911" alt="image" src="https://github.com/user-attachments/assets/2f257808-72da-48e8-a862-36a3f7c85f69" />
**Quản lý Kho & Đối tác:
  ** Lập Phiếu nhập hàng, Quản lý danh sách Nhà cung cấp.
  <img width="1912" height="908" alt="image" src="https://github.com/user-attachments/assets/3c213213-57c6-4aaa-acdf-b00a59abf036" />
**Marketing & Khách hàng:
  ** Quản lý mã Khuyến mãi, Kiểm duyệt Đánh giá, Quản lý Minigame, Xem thông tin và trạng thái tài khoản Khách hàng.
  <img width="1912" height="907" alt="image" src="https://github.com/user-attachments/assets/bad48b3c-f9a7-4fb8-80a1-07da1e5278a9" />
**Báo cáo & Phân tích:
  ** Bảng điều khiển (Dashboard) thống kê doanh thu trực quan, giúp chủ cửa hàng ra quyết định kinh doanh.
