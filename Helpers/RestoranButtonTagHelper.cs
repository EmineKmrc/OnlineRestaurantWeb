using Microsoft.AspNetCore.Razor.TagHelpers;

namespace OnlineRestaurant.Helpers
{
    [HtmlTargetElement("restoran-button")]
    public class RestoranButtonTagHelper : TagHelper
    {
        public string RenkTipi { get; set; } = "olive"; // Varsayılan renk

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "button";
            string bgLabel = RenkTipi == "olive" ? "var(--pale-olive)" : "var(--charcoal-brown)";

            output.Attributes.SetAttribute("style",
                $"background-color:{bgLabel}; color:white; border:none; padding:10px 20px; border-radius:5px; cursor:pointer; font-weight:bold;");
        }
    }
}