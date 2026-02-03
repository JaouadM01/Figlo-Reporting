using System.Text;
using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class ForcedPageBreak : ChartWidget
    {
        public ForcedPageBreak()
        {
            Position = new Position();
            AltText = "";
            Content =
                @"
                ";
            CustomCss = PreviewHtml = Content;
        }

        public override async Task<string> RenderAsync(object clientData)
        {
            return Content;
        }
    }
}
