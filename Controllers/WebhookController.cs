using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        private readonly BakeryShopContext _context;

        public WebhookController(BakeryShopContext context)
        {
            _context = context;
        }

        // ==========================================
        // API NHẬN THÔNG BÁO TỪ SEPAY (api/webhook/sepay)
        // ==========================================
        [HttpPost("sepay")]
        public async Task<IActionResult> SePayCallback([FromBody] SePayWebhookPayload payload)
        {
            // 1. Bỏ qua nếu dữ liệu rỗng hoặc là giao dịch TRỪ TIỀN (transferType != "in")
            if (payload == null || payload.transferType != "in")
            {
                return Ok(new { success = false, message = "Bỏ qua giao dịch này" });
            }

            // 2. Tìm mã đơn hàng trong nội dung chuyển khoản (Ví dụ: khách ghi "CK MDH123")
            // Regex @"MDH(\d+)" sẽ tìm chữ MDH và lấy các con số liền sau nó.
            var match = Regex.Match(payload.content, @"MDH(\d+)");
            if (match.Success)
            {
                int orderId = int.Parse(match.Groups[1].Value);

                // 3. Tìm hóa đơn tương ứng trong Database
                var hoadon = await _context.HoaDons.FindAsync(orderId);

                // Nếu tìm thấy hóa đơn và hóa đơn đó CHƯA THANH TOÁN
                if (hoadon != null && hoadon.DaThanhToan == false)
                {
                    // 4. Kiểm tra khách có chuyển đủ tiền không (Số tiền nhận >= Tổng tiền hóa đơn)
                    if ((decimal)payload.transferAmount >= hoadon.TongTien)
                    {
                        // CẬP NHẬT TRẠNG THÁI TỰ ĐỘNG
                        hoadon.DaThanhToan = true;
                        hoadon.TinhTrang = "Chờ xác nhận"; // Đã nhận tiền, báo Admin chuẩn bị đơn

                        await _context.SaveChangesAsync();

                        return Ok(new { success = true, message = "Đã cập nhật đơn hàng tự động thành công!" });
                    }
                }
            }

            return Ok(new { success = true, message = "Nhận thành công nhưng không khớp đơn hàng hoặc không đủ tiền." });
        }
    }

    // ==========================================
    // CLASS MÔ PHỎNG DỮ LIỆU SEPAY GỬI VỀ
    // ==========================================
    public class SePayWebhookPayload
    {
        public int id { get; set; }
        public string gateway { get; set; }
        public string transactionDate { get; set; }
        public string accountNumber { get; set; }
        public string content { get; set; } // Nội dung CK khách ghi
        public string transferType { get; set; } // "in" là tiền vào, "out" là tiền ra
        public double transferAmount { get; set; } // Số tiền chuyển
        public double accumulated { get; set; }
        public string referenceCode { get; set; }
    }
}