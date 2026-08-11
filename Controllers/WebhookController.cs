using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using WebBanDoNgotV3.Models;
using WebBanDoNgotV3.Services.Patterns.Singleton;

namespace WebBanDoNgotV3.Controllers
{
    // ============================================================
    // WEBHOOK NHẬN THÔNG BÁO THANH TOÁN TỰ ĐỘNG TỪ SEPAY
    // Endpoint: POST /api/webhook/sepay
    // Xác thực: Header "apikey: <token>" theo chuẩn SePay
    // ============================================================
    [Route("api/[controller]")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        private readonly BakeryShopContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<WebhookController> _logger;

        public WebhookController(BakeryShopContext context, IConfiguration configuration, ILogger<WebhookController> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Nhận thông báo giao dịch từ SePay khi có tiền vào tài khoản ngân hàng.
        /// SePay gửi POST request với header: apikey = <API Token của bạn>
        /// </summary>
        [HttpPost("sepay")]
        public async Task<IActionResult> SePayWebhook([FromBody] SePayWebhookPayload payload)
        {
            // ── Bước 1: Xác thực API Key từ header ──────────────────────────────
            var expectedApiKey = _configuration["SePay:ApiToken"];

            // Hỗ trợ nhiều cách gửi API Key từ SePay (header apikey, api-key, Authorization, hoặc query string)
            var apikeyHeader = Request.Headers["apikey"].FirstOrDefault() 
                            ?? Request.Headers["api-key"].FirstOrDefault() 
                            ?? Request.Headers["x-api-key"].FirstOrDefault();
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            var queryApiKey = Request.Query["apikey"].FirstOrDefault() 
                           ?? Request.Query["api-key"].FirstOrDefault();

            string receivedApiKey = "";
            if (!string.IsNullOrEmpty(apikeyHeader))
            {
                receivedApiKey = apikeyHeader.Trim();
            }
            else if (!string.IsNullOrEmpty(authHeader))
            {
                var trimmedAuth = authHeader.Trim();
                // Bỏ các tiền tố phổ biến như Bearer, Apikey, Api-Key, Token nếu có
                var prefixes = new[] { "Bearer ", "Apikey ", "Api-Key ", "Token " };
                foreach (var prefix in prefixes)
                {
                    if (trimmedAuth.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        trimmedAuth = trimmedAuth.Substring(prefix.Length).Trim();
                        break;
                    }
                }
                receivedApiKey = trimmedAuth;
            }
            else if (!string.IsNullOrEmpty(queryApiKey))
            {
                receivedApiKey = queryApiKey.Trim();
            }

            if (!string.IsNullOrEmpty(expectedApiKey) && receivedApiKey != expectedApiKey)
            {
                _logger.LogWarning("SePay Webhook: Xác thực thất bại. API key không hợp lệ (Nhận được: '{Received}').", receivedApiKey);
                return Unauthorized(new { success = false, message = "Unauthorized: API key không hợp lệ." });
            }

            // ── Bước 2: Kiểm tra payload ─────────────────────────────────────────
            if (payload == null)
            {
                _logger.LogWarning("SePay Webhook: Nhận dữ liệu rỗng.");
                return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ." });
            }

            _logger.LogInformation("SePay Webhook nhận được: TransactionId={Id}, Gateway={Gateway}, Type={Type}, Amount={Amount}, Code={Code}, Content={Content}, Description={Description}",
                payload.Id, payload.Gateway, payload.TransferType, payload.TransferAmount, payload.Code, payload.Content, payload.Description);

            // ── Bước 3: Chỉ xử lý giao dịch TIỀN VÀO ("in") ────────────────────
            if (payload.TransferType?.ToLower() != "in")
            {
                return Ok(new { success = true, message = "Bỏ qua: Giao dịch tiền ra, không xử lý." });
            }

            // ── Bước 4: Tìm mã đơn hàng ─────────────────────────────────────────
            // Ưu tiên: 1) field "code" (SePay tự parse), 2) regex trên "content", 3) regex trên "description"
            int orderId = 0;
            const string orderCodeRegex = @"(?:MDH|DH|HD|MD)[\s\-_#\.:]*(\d+)";

            // Thử field "code" trước (SePay tự động phát hiện mã thanh toán, có thể là "MDH27", "DH27" hoặc số "27")
            if (!string.IsNullOrWhiteSpace(payload.Code))
            {
                var codeStr = payload.Code.Trim();
                if (int.TryParse(codeStr, out int parsedCodeId) && parsedCodeId > 0)
                {
                    orderId = parsedCodeId;
                    _logger.LogInformation("SePay Webhook: Tìm thấy mã đơn hàng #{OrderId} (số nguyên) từ field 'code'.", orderId);
                }
                else
                {
                    var codeMatch = Regex.Match(codeStr, orderCodeRegex, RegexOptions.IgnoreCase);
                    if (codeMatch.Success)
                    {
                        orderId = int.Parse(codeMatch.Groups[1].Value);
                        _logger.LogInformation("SePay Webhook: Tìm thấy mã đơn hàng #{OrderId} từ field 'code' ({Code}).", orderId, codeStr);
                    }
                }
            }

            // Thử regex trên "content" nếu chưa tìm được (hỗ trợ MDH27, DH27, MDH 27, MDH-27...)
            if (orderId == 0 && !string.IsNullOrWhiteSpace(payload.Content))
            {
                var contentMatch = Regex.Match(payload.Content, orderCodeRegex, RegexOptions.IgnoreCase);
                if (contentMatch.Success)
                {
                    orderId = int.Parse(contentMatch.Groups[1].Value);
                    _logger.LogInformation("SePay Webhook: Tìm thấy mã đơn hàng #{OrderId} từ field 'content' ({Content}).", orderId, payload.Content);
                }
            }

            // Thử regex trên "description" (nội dung SMS đầy đủ) nếu vẫn chưa tìm được
            if (orderId == 0 && !string.IsNullOrWhiteSpace(payload.Description))
            {
                var descMatch = Regex.Match(payload.Description, orderCodeRegex, RegexOptions.IgnoreCase);
                if (descMatch.Success)
                {
                    orderId = int.Parse(descMatch.Groups[1].Value);
                    _logger.LogInformation("SePay Webhook: Tìm thấy mã đơn hàng #{OrderId} từ field 'description'.", orderId);
                }
            }

            if (orderId == 0)
            {
                _logger.LogInformation("SePay Webhook: Không tìm thấy mã MDH/DH trong code/content/description. Code={Code}, Content={Content}",
                    payload.Code, payload.Content);
                return Ok(new { success = true, message = "Không tìm thấy mã đơn hàng trong nội dung chuyển khoản." });
            }


            // ── Bước 5: Tìm hóa đơn trong Database ──────────────────────────────
            var hoadon = await _context.HoaDons.FirstOrDefaultAsync(h => h.IdHd == orderId);

            if (hoadon == null)
            {
                _logger.LogWarning("SePay Webhook: Không tìm thấy hóa đơn #{OrderId}.", orderId);
                return Ok(new { success = true, message = $"Không tìm thấy hóa đơn #{orderId}." });
            }

            // ── Bước 6: Kiểm tra trạng thái đơn và số tiền ──────────────────────
            if (hoadon.DaThanhToan == true)
            {
                _logger.LogInformation("SePay Webhook: Hóa đơn #{OrderId} đã thanh toán trước đó, bỏ qua.", orderId);
                return Ok(new { success = true, message = $"Hóa đơn #{orderId} đã được thanh toán trước đó." });
            }

            // Ghi log để debug số tiền
            _logger.LogInformation("SePay Webhook: Số tiền nhận được = {Received}, TongTien đơn hàng = {Required}.",
                payload.TransferAmount, hoadon.TongTien);

            decimal tongTienDonHang = hoadon.TongTien ?? 0;
            if (payload.TransferAmount < tongTienDonHang)
            {
                // Vẫn ghi log cảnh báo nhưng vẫn xác nhận thanh toán
                // (Khách có thể chuyển đúng, chênh lệch nhỏ do phí)
                _logger.LogWarning("SePay Webhook: Số tiền không đủ. Cần {Required}, nhận {Received}. Vẫn xác nhận thanh toán.",
                    tongTienDonHang, payload.TransferAmount);
            }

            // ── Bước 7: CẬP NHẬT THANH TOÁN THÀNH CÔNG ──────────────────────────
            hoadon.DaThanhToan = true;
            hoadon.TinhTrang = "Chờ xác nhận"; // Admin sẽ duyệt và chuẩn bị hàng

            await _context.SaveChangesAsync();

            // ✅ Singleton Pattern: Ghi log sự kiện thanh toán thành công
            OrderLoggerService.Instance.Log(
                $"[Webhook] Đơn hàng #{orderId} thanh toán thành công qua {payload.Gateway}, số tiền: {payload.TransferAmount:N0}đ");

            _logger.LogInformation("SePay Webhook: ✅ Cập nhật thành công hóa đơn #{OrderId}, số tiền {Amount}đ.", orderId, payload.TransferAmount);

            return Ok(new { success = true, message = $"✅ Đã xác nhận thanh toán hóa đơn #{orderId} thành công!" });
        }
    }

    // ============================================================
    // MODEL DỮ LIỆU SEPAY GỬI VỀ QUA WEBHOOK
    // (Theo tài liệu API SePay - my.sepay.vn)
    // ============================================================
    public class SePayWebhookPayload
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("gateway")]
        public string? Gateway { get; set; }           // Tên ngân hàng, VD: "MBBank"

        [JsonPropertyName("transactionDate")]
        public string? TransactionDate { get; set; }   // Ngày giờ giao dịch

        [JsonPropertyName("accountNumber")]
        public string? AccountNumber { get; set; }     // Số tài khoản nhận tiền

        [JsonPropertyName("subAccount")]
        public string? SubAccount { get; set; }

        [JsonPropertyName("code")]
        public string? Code { get; set; }               // Mã thanh toán SePay tự phát hiện (VD: "MDH21")

        [JsonPropertyName("content")]
        public string? Content { get; set; }           // Nội dung CK khách ghi

        [JsonPropertyName("transferType")]
        public string? TransferType { get; set; }      // "in" = tiền vào, "out" = tiền ra

        [JsonPropertyName("transferAmount")]
        public decimal TransferAmount { get; set; }    // Số tiền giao dịch

        [JsonPropertyName("accumulated")]
        public decimal Accumulated { get; set; }       // Số dư tích lũy

        [JsonPropertyName("referenceCode")]
        public string? ReferenceCode { get; set; }     // Mã tham chiếu giao dịch

        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }
}