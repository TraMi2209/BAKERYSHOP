using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using WebBanDoNgotV3.Components;

namespace WebBanDoNgotV3.TagHelpers
{
    [HtmlTargetElement("cart-btn")]
    public class CartBtnTagHelper : TagHelper
    {
        private readonly IHtmlHelper _htmlHelper;

        public CartBtnTagHelper(IHtmlHelper htmlHelper)
        {
            _htmlHelper = htmlHelper;
        }

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; }

        public int ProductId { get; set; }
        public string CssClass { get; set; } = "btn btn-gold rounded-0 px-4 fw-bold text-uppercase shadow-sm";
        public string Text { get; set; } = "Thêm vào giỏ";
        public string Style { get; set; } = "font-size: 0.8rem;";
        public string QuantityInputId { get; set; } = "";
        public bool ShowIcon { get; set; } = false;

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            ((IViewContextAware)_htmlHelper).Contextualize(ViewContext);

            var parameters = new { ProductId = ProductId, CssClass = CssClass, Style = Style, Text = Text, QuantityInputId = QuantityInputId, ShowIcon = ShowIcon };
            var content = await _htmlHelper.RenderComponentAsync<AddToCartBtn>(RenderMode.ServerPrerendered, parameters);

            output.TagName = null; // Không tự sinh ra thẻ <cart-btn> bọc ngoài
            output.Content.SetHtmlContent(content);
        }
    }
}
