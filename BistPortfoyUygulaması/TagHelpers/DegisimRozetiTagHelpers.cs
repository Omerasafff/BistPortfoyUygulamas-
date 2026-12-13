using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BistPortfoyUygulaması.TagHelpers
{
    public class DegisimRozetiTagHelper : TagHelper
    {
       
        public decimal Oran { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;

            if (Oran > 0)
            {
                output.Attributes.SetAttribute("class", "badge bg-success");
                output.Content.SetContent($"▲ +%{Oran:N2}");
            }
            else if (Oran < 0)
            {
                output.Attributes.SetAttribute("class", "badge bg-danger");
                output.Content.SetContent($"▼ -%{Math.Abs(Oran):N2}");
            }
            else
            {
                output.Attributes.SetAttribute("class", "badge bg-secondary");
                output.Content.SetContent("%0,00");
            }
        }
    }
}