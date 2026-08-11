using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using System.Text.Json;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminChatAIController : Controller
    {
        private readonly BakeryShopContext _context;
        private readonly IConfiguration _configuration;

        public AdminChatAIController(BakeryShopContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] AdminChatMessageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Message))
            {
                return Json(new { success = false, message = "Tin nhắn không được bỏ trống." });
            }

            string apiKey = _configuration["GeminiAI:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                return Json(new { success = false, message = "Chưa cấu hình API Key cho AI." });
            }

            // --- LẤY DỮ LIỆU THỐNG KÊ TỪ DATABASE ---
            var contextBuilder = new System.Text.StringBuilder();
            contextBuilder.AppendLine("Đây là các số liệu thống kê hiện tại của cửa hàng Bakery Shop (dữ liệu thực tế), hãy sử dụng để báo cáo cho Admin:");

            try
            {
                var now = DateTime.Now;
                // 1. Lấy hóa đơn Đã thanh toán (Khớp với logic của Admin Dashboard)
                var completedOrders = await _context.HoaDons.AsNoTracking()
                    .Where(h => h.DaThanhToan == true && h.TongTien.HasValue)
                    .Select(h => new { h.IdHd, h.NgayLapHd, h.TongTien, h.IdUser, h.TienVanChuyen })
                    .ToListAsync();
                
                // 2. Tổng doanh thu (không tính tiền vận chuyển nếu có yêu cầu, ở đây tính theo TongTien)
                decimal totalRevenue = completedOrders.Sum(h => h.TongTien ?? 0);
                contextBuilder.AppendLine($"- Tổng doanh thu toàn hệ thống từ trước đến nay: {totalRevenue:N0} VNĐ.");

                // Doanh thu theo ngày/tháng/năm hiện tại
                decimal todayRevenue = completedOrders.Where(h => h.NgayLapHd.HasValue && h.NgayLapHd.Value.Date == now.Date).Sum(h => h.TongTien ?? 0);
                decimal monthRevenue = completedOrders.Where(h => h.NgayLapHd.HasValue && h.NgayLapHd.Value.Month == now.Month && h.NgayLapHd.Value.Year == now.Year).Sum(h => h.TongTien ?? 0);
                decimal yearRevenue = completedOrders.Where(h => h.NgayLapHd.HasValue && h.NgayLapHd.Value.Year == now.Year).Sum(h => h.TongTien ?? 0);

                contextBuilder.AppendLine($"- Doanh thu hôm nay ({now:dd/MM/yyyy}): {todayRevenue:N0} VNĐ.");
                contextBuilder.AppendLine($"- Doanh thu tháng này ({now.Month}/{now.Year}): {monthRevenue:N0} VNĐ.");
                contextBuilder.AppendLine($"- Doanh thu năm nay ({now.Year}): {yearRevenue:N0} VNĐ.");

                // 3. Khách hàng thân thiết (mua nhiều tiền nhất)
                var topCustomers = completedOrders
                    .Where(h => h.IdUser.HasValue)
                    .GroupBy(h => h.IdUser)
                    .Select(g => new { IdUser = g.Key, TotalSpent = g.Sum(x => x.TongTien ?? 0) })
                    .OrderByDescending(x => x.TotalSpent)
                    .Take(3)
                    .ToList();

                if (topCustomers.Any())
                {
                    var userIds = topCustomers.Select(c => c.IdUser).ToList();
                    var users = await _context.NguoiDungs.AsNoTracking().Where(u => userIds.Contains(u.IdUser)).ToDictionaryAsync(u => u.IdUser, u => u.HoTen);
                    
                    contextBuilder.AppendLine("- Top 3 khách hàng mua nhiều nhất:");
                    foreach (var c in topCustomers)
                    {
                        string name = users.ContainsKey(c.IdUser.Value) ? users[c.IdUser.Value] : "Khách ẩn danh";
                        contextBuilder.AppendLine($"  + {name}: {c.TotalSpent:N0} VNĐ");
                    }
                }

                // 4. Sản phẩm bán chạy nhất
                var completedOrderIds = completedOrders.Select(h => h.IdHd).ToList();
                var orderDetails = await _context.ChiTietHds.AsNoTracking()
                    .Where(c => completedOrderIds.Contains(c.IdHd))
                    .GroupBy(c => c.IdSp)
                    .Select(g => new { IdSp = g.Key, TotalSold = g.Sum(x => x.SoLuong ?? 0), TotalRevenue = g.Sum(x => (x.SoLuong ?? 0) * (x.GiaBan ?? 0)) })
                    .OrderByDescending(x => x.TotalSold)
                    .Take(5)
                    .ToListAsync();

                if (orderDetails.Any())
                {
                    var productIds = orderDetails.Select(o => o.IdSp).ToList();
                    var products = await _context.SanPhams.AsNoTracking().Where(p => productIds.Contains(p.IdSp)).ToDictionaryAsync(p => p.IdSp, p => p.TenSp);

                    contextBuilder.AppendLine("- Top 5 sản phẩm bán chạy nhất (theo số lượng):");
                    foreach (var o in orderDetails)
                    {
                        string pName = products.ContainsKey(o.IdSp) ? products[o.IdSp] : "Sản phẩm không xác định";
                        contextBuilder.AppendLine($"  + {pName}: Đã bán {o.TotalSold} cái (Mang lại {o.TotalRevenue:N0} VNĐ)");
                    }
                }
            }
            catch (Exception ex)
            {
                contextBuilder.AppendLine("Lưu ý: Không thể tải đầy đủ số liệu thống kê lúc này do trục trặc hệ thống.");
                Console.WriteLine("Lỗi truy vấn thống kê: " + ex.Message);
            }

            // --- TẠO SYSTEM PROMPT ---
            string systemPrompt = @"Bạn là AI Trợ lý Quản trị (Admin NPC) của hệ thống Bakery Shop.
Nhiệm vụ của bạn là:
- Đóng vai trò là một trợ lý thông minh, hỗ trợ Admin trong việc xem xét báo cáo, thống kê và tình hình kinh doanh.
- Trả lời các câu hỏi về doanh thu, số lượng bán ra, khách hàng dựa CHÍNH XÁC vào số liệu vừa được cung cấp bên dưới. Không tự bịa ra số liệu.
- Phân tích ngắn gọn xu hướng bán hàng nếu Admin yêu cầu (vd: bánh nào đang hot, nên tập trung bán gì).
- Trả lời chuyên nghiệp nhưng vẫn có nét thân thiện (có thể dùng emoji để sinh động như 📈, 📊, 🍰, 💰).
- Nếu Admin hỏi các vấn đề ngoài lề quản trị hoặc cửa hàng, hãy khuyên họ tập trung vào công việc kinh doanh và hệ thống hiện tại.
- Formatting câu trả lời đẹp mắt bằng HTML hoặc markdown cơ bản nếu cần (trong phạm vi khung chat nhỏ, ưu tiên dấu gạch đầu dòng và xuống dòng).
- Khi Admin yêu cầu vẽ biểu đồ (Chart), hãy sử dụng ASCII art, biểu tượng (như █, ▄, vv) hoặc Markdown Table nhỏ gọn để trực quan hóa số liệu doanh thu hoặc sản phẩm bán chạy. Đừng trả lời từ chối vẽ biểu đồ.";

            string fullPrompt = systemPrompt + "\n\n" + contextBuilder.ToString() + "\n\nCâu hỏi của Admin: " + request.Message;

            // Gọi API Gemini
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = fullPrompt } } }
                }
            };

            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);

                    var jsonBody = JsonSerializer.Serialize(requestBody);
                    var content = new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        using (var doc = JsonDocument.Parse(responseString))
                        {
                            var candidates = doc.RootElement.GetProperty("candidates");
                            if (candidates.GetArrayLength() == 0)
                                return Json(new { success = false, message = "AI không trả về kết quả. Vui lòng thử lại!" });

                            var generatedText = candidates[0]
                                .GetProperty("content")
                                .GetProperty("parts")[0]
                                .GetProperty("text").GetString();

                            return Json(new { success = true, botMessage = generatedText });
                        }
                    }
                    else
                    {
                        return Json(new { success = false, message = "Lỗi kết nối AI Bot Admin." });
                    }
                }
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Hệ thống đang rớt mạng, vui lòng thử lại sau." });
            }
        }
    }

    public class AdminChatMessageRequest
    {
        public string Message { get; set; }
    }
}
