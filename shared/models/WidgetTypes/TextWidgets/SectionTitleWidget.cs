namespace Figlo.Shared.Models.WidgetTypes
{
    public class SectionTitleWidget : TextWidget
    {
        public SectionTitleWidget()
        {
            Position = new Position();
            AltText = "Text Widget - Title";
            Content = @"<div class='section-title-widget'>Section Title</div>";
            PreviewHtml = @"<div class='section-title-widget'>Section Title</div>";
            CustomCss =
                @"
                .section-title-widget {
                    font-family: 'Segoe UI', sans-serif;
                    font-size: 18px;
                    font-weight: 600;
                    color: #333;
                    margin: 16px 0 10px 0;
                    line-height: 1.3;
                    padding-bottom: 6px;
                }";
        }

        public override Task<string> RenderAsync(object renderData)
        {
            // For SectionTitleWidget, no dynamic data is needed, so just return the Content
            return Task.FromResult(Content ?? "");
        }
    }
}
