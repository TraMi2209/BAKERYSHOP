using Microsoft.AspNetCore.Razor.TagHelpers;

namespace WebBanDoNgotV3.TagHelpers
{
    [HtmlTargetElement("price-format")]
    public class PriceFormatTagHelper : TagHelper
    {
        public decimal? Value { get; set; }
        
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span"; 
            if (Value.HasValue)
            {
                output.Content.SetContent($"{Value.Value.ToString("#,##0")} đ");
            }
            else
            {
                output.Content.SetContent("Liên hệ");
            }
        }
    }
}
