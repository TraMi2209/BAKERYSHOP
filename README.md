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
* **Xác thực & Bảo mật:** Đăng ký, Đăng nhập, Đăng xuất, Quản lý hồ sơ cá nhân.
<img width="940" height="436" alt="image" src="https://github.com/user-attachments/assets/d67d8e43-6020-41b7-8cb8-03e405a2763b" />
* **Khám phá sản phẩm:** Xem danh sách, lọc và tìm kiếm bánh theo tên hoặc danh mục.
<img width="940" height="463" alt="image" src="https://github.com/user-attachments/assets/b93c7175-47ae-4acf-a0e8-f7836465814c" />
* **Tương tác & Mua sắm:** 
  * Quản lý Giỏ hàng (Thêm, sửa, xóa sản phẩm).
  <img width="939" height="435" alt="image" src="https://github.com/user-attachments/assets/5fb3050e-8b66-46b1-bbbf-d7bf228df139" />
  * Đặt hàng và Thanh toán đa kênh (Thanh toán khi nhận hàng - COD, Chuyển khoản QR/Webhook qua SePay, Cổng thanh toán VNPay).
  * Đánh giá và bình luận sản phẩm sau khi mua.
* **Tiện ích mở rộng:** 
  * Trợ lý ảo **Gemini AI** hỗ trợ tư vấn chọn bánh 24/7.
  * Tham gia Mini game (Vòng quay may mắn) để nhận mã giảm giá.
  * Gửi liên hệ, phản hồi hoặc yêu cầu đặt bánh theo thiết kế riêng.

### ⚙️ Dành cho Quản trị viên & Nhân viên (Admin/Staff)
* **Quản lý Bán hàng:** Xem danh sách đơn hàng, Cập nhật trạng thái vòng đời đơn hàng (áp dụng State Pattern).
<img width="940" height="529" alt="image" src="https://github.com/user-attachments/assets/7b70851a-721d-47e6-8090-a8513ac36e46" />
* **Quản lý Danh mục:** Thêm, Sửa, Xóa thông tin Sản phẩm, Loại bánh, Thương hiệu (hình ảnh lưu trữ an toàn trên Cloudinary).
<img width="940" height="529" alt="image" src="https://github.com/user-attachments/assets/93c27cec-2198-45a2-ac81-6e421029678e" />
* **Quản lý Kho & Đối tác:** Lập Phiếu nhập hàng, Quản lý danh sách Nhà cung cấp.
<img width="940" height="529" alt="image" src="https://github.com/user-attachments/assets/4ce0c0fc-21dc-4871-a94f-c862e49cdf68" />
* **Marketing & Khách hàng:** Quản lý mã Khuyến mãi, Kiểm duyệt Đánh giá, Quản lý Minigame, Xem thông tin và trạng thái tài khoản Khách hàng.
* **Báo cáo & Phân tích:** Bảng điều khiển (Dashboard) thống kê doanh thu trực quan, giúp chủ cửa hàng ra quyết định kinh doanh.
