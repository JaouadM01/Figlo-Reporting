namespace Figlo.Shared.Models.WidgetTypes
{
    public class PageTitleWidget : TextWidget
    {
        public PageTitleWidget()
        {
            Position = new Position();
            AltText = "Text Widget - Title";
            Content = @"<div class='page-title-widget'>Page Title</div>";
            PreviewHtml = @"<div class='page-title-widget'>Page Title</div>";
            CustomCss =
                @"
                .page-title-widget {
                    font-family: 'Segoe UI', sans-serif;
                    font-size: 28px;
                    font-weight: 700;
                    color: #1a1a1a;
                    margin: 12px 0 18px 0;
                    line-height: 1.3;
                    padding-bottom: 8px;
                }";
        }

        public override Task<string> RenderAsync(object renderData)
        {
            // For PageTitleWidget, no dynamic data is needed, so just return the Content
            return Task.FromResult(Content ?? "");
        }
    }
}
