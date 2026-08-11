using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using System.Text.Json;

namespace WebBanDoNgotV3.Controllers
{
    public class ChatAIController : Controller
    {
        private readonly BakeryShopContext _context;
        private readonly IConfiguration _configuration;

        public ChatAIController(BakeryShopContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatMessageRequest request)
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

            // 1. Lấy danh sách sản phẩm đang bán
            var activeProducts = await _context.SanPhams.AsNoTracking()
                .Where(s => s.TinhTrang == true)
                .Select(s => new {
                    s.IdSp,
                    s.TenSp,
                    s.GiaBan,
                    s.MoTa
                })
                .ToListAsync();

            // Ráp thành chuỗi context
            var contextBuilder = new System.Text.StringBuilder();
            contextBuilder.AppendLine("Danh sách các loại bánh hiện đang bán tại tiệm Bakery Shop (thông tin nội bộ, hãy sử dụng để tư vấn cho khách hàng):");
            foreach (var sp in activeProducts)
            {
                contextBuilder.AppendLine($"- Tên bánh: {sp.TenSp}, Giá: {sp.GiaBan ?? 0:N0} VNĐ, Mô tả: {sp.MoTa?.Replace("\n", " ") ?? "Không có mô tả"}");
            }
            contextBuilder.AppendLine();

            string systemPrompt = @"Bạn là Chibi AI, một nhân viên tư vấn dễ thương, ngọt ngào và nhiệt tình của tiệm bánh ngọt Bakery Shop.
Nhiệm vụ của bạn là:
- Luôn giữ thái độ thân thiện, xưng hô 'mình' và gọi khách hàng là 'bạn'. Có thể dùng các emoji dễ thương.
- Dựa vào danh sách bánh của tiệm (được cung cấp bên dưới) để tư vấn, gợi ý bánh cho khách hàng khi họ hỏi.
- Nếu khách hỏi loại bánh không có trong danh sách, hãy thông báo tiệm hiện chưa có nhưng gợi ý một loại bánh khác tương tự hoặc ngon nhất trong tiệm.
- Nếu khách hỏi có vị sao, ngọt, đắng, thì hãy tư vấn dựa trên mô tả, hoặc đưa ra các vị phổ thông dựa vào tên bánh nếu mô tả không cung cấp.
- Nếu khách hỏi ngoài lề (không liên quan bánh ngọt hoặc cửa hàng), hãy khéo léo từ chối và hướng cuộc trò chuyện quay lại các loại bánh của Bakery Shop.
- Câu trả lời nên ngắn gọn, súc tích (khoảng 3-4 câu), không quá dài dòng để phù hợp với khung chat nhỏ.";

            string fullPrompt = systemPrompt + "\n\n" + contextBuilder.ToString() + "\nTin nhắn của khách hàng: " + request.Message;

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
                        return Json(new { success = false, message = "Lỗi kết nối AI." });
                    }
                }
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Hệ thống đang bận, vui lòng thử lại sau." });
            }
        }
    }

    public class ChatMessageRequest
    {
        public string Message { get; set; }
    }
}
