using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using System.IO;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
// Khai báo thêm thư viện Cloudinary và IConfiguration
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration; // Dùng để đọc API Key từ appsettings.json

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SanPhamsController : Controller
    {
        private readonly BakeryShopContext _context;
        private readonly IConfiguration _configuration; // Khai báo biến đọc cấu hình

        // Sửa lại hàm khởi tạo (Constructor) để nhận IConfiguration
        public SanPhamsController(BakeryShopContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // ==========================================
        // CÁC CHỨC NĂNG CRUD ĐÃ ĐƯỢC CHUYỂN SANG RAZOR PAGES
        // Nằm trong thư mục: WebBanDoNgotV3/Areas/Admin/Pages/SanPhams/
        // ==========================================

        // ==========================================
        // TÍCH HỢP AI: TỰ ĐỘNG VIẾT MÔ TẢ
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> GenerateDescriptionAI(string tenSp, IFormFile? imageFile)
        {
            if (string.IsNullOrWhiteSpace(tenSp))
                return Json(new { success = false, message = "Vui lòng nhập tên bánh trước!" });

            // Lấy API Key từ appsettings.json
            string? apiKey = _configuration["GeminiAI:ApiKey"];

            if (string.IsNullOrEmpty(apiKey))
                return Json(new { success = false, message = "Chưa cấu hình API Key cho AI!" });

            // Dùng gemini-2.5-flash
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            // Câu lệnh yêu cầu AI viết mô tả
            var prompt = $"Đóng vai một chuyên gia marketing cho tiệm bánh ngọt Bakery Shop. Hãy viết một đoạn mô tả sản phẩm thật hấp dẫn, ngọt ngào (khoảng 3-4 câu), có sử dụng emoji phù hợp cho chiếc bánh có tên là: '{tenSp}'. Nếu có hình ảnh kèm theo, hãy phân tích hình ảnh để miêu tả thêm về màu sắc, hình dáng, hoặc thành phần đặc trưng để bài viết chân thật nhất. Chỉ trả về nội dung mô tả, không cần tiêu đề.";

            object requestBody;

            if (imageFile != null && imageFile.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await imageFile.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    string base64String = Convert.ToBase64String(fileBytes);
                    string mimeType = imageFile.ContentType;

                    requestBody = new
                    {
                        contents = new[]
                        {
                            new
                            {
                                parts = new object[]
                                {
                                    new { text = prompt },
                                    new
                                    {
                                        inlineData = new
                                        {
                                            mimeType = mimeType,
                                            data = base64String
                                        }
                                    }
                                }
                            }
                        }
                    };
                }
            }
            else
            {
                requestBody = new
                {
                    contents = new[]
                    {
                        new { parts = new[] { new { text = prompt } } }
                    }
                };
            }

            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);

                    var jsonBody = System.Text.Json.JsonSerializer.Serialize(requestBody);
                    var content = new System.Net.Http.StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        using (var doc = System.Text.Json.JsonDocument.Parse(responseString))
                        {
                            var candidates = doc.RootElement.GetProperty("candidates");
                            if (candidates.GetArrayLength() == 0)
                                return Json(new { success = false, message = "AI không trả về kết quả. Vui lòng thử lại!" });

                            var generatedText = candidates[0]
                                .GetProperty("content")
                                .GetProperty("parts")[0]
                                .GetProperty("text").GetString();

                            return Json(new { success = true, data = generatedText });
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[Gemini AI] HTTP {(int)response.StatusCode}: {responseString}");

                        // Phân tích lỗi cụ thể từ Google API
                        string errorMsg = $"Lỗi từ AI server (HTTP {(int)response.StatusCode}).";
                        try
                        {
                            using var errDoc = System.Text.Json.JsonDocument.Parse(responseString);
                            if (errDoc.RootElement.TryGetProperty("error", out var errEl) &&
                                errEl.TryGetProperty("message", out var msgEl))
                            {
                                errorMsg = "Lỗi AI: " + msgEl.GetString();
                            }
                        }
                        catch { /* bỏ qua nếu không parse được */ }

                        return Json(new { success = false, message = errorMsg });
                    }
                }
            }
            catch (TaskCanceledException)
            {
                return Json(new { success = false, message = "Yêu cầu AI bị timeout. Vui lòng thử lại!" });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Gemini AI] Exception: " + ex.ToString());
                return Json(new { success = false, message = "Lỗi kết nối: " + ex.Message });
            }
        }

        private void LoadDropdowns(SanPham? sp = null)
        {
            ViewData["IdKm"] = new SelectList(_context.KhuyenMais.Where(k => k.TinhTrang == true), "IdKm", "MaKm", sp?.IdKm);
            ViewData["IdLoaiSp"] = new SelectList(_context.LoaiSps.Where(l => l.TinhTrang == true), "IdLoaiSp", "TenLoai", sp?.IdLoaiSp);
            ViewData["IdNcc"] = new SelectList(_context.NhaCungCaps, "IdNcc", "TenNcc", sp?.IdNcc);
            ViewData["IdTh"] = new SelectList(_context.ThuongHieus.Where(t => t.TinhTrang == true), "IdTh", "TenTh", sp?.IdTh);
        }
    }
}