using System;
using Microsoft.AspNetCore.Razor.TagHelpers;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.TagHelpers
{
    [HtmlTargetElement("sale-badge")]
    public class SaleBadgeTagHelper : TagHelper
    {
        public KhuyenMai KhuyenMai { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            if (KhuyenMai == null || KhuyenMai.GiaTri <= 0 || KhuyenMai.TinhTrang == false)
            {
                output.SuppressOutput(); // Không render gì cả nếu không có khuyến mãi
                return;
            }

            if (KhuyenMai.NgayKetThuc.HasValue && KhuyenMai.NgayKetThuc.Value < DateTime.Now)
            {
                 output.SuppressOutput(); // Không render nếu đã hết hạn
                 return;
            }

            output.TagName = "span";
            
            // Lấy class hiện tại nếu có
            if (context.AllAttributes.TryGetAttribute("class", out var classAttr))
            {
                output.Attributes.SetAttribute("class", classAttr.Value.ToString() + " badge bg-danger shadow-sm");
            }
            else 
            {
                output.Attributes.SetAttribute("class", "badge bg-danger shadow-sm");
            }

            string text = KhuyenMai.LoaiKm == true ? $"-{KhuyenMai.GiaTri?.ToString("#,##0")}đ" : $"-{KhuyenMai.GiaTri}%";
            output.Content.SetContent(text);
        }
    }
}
