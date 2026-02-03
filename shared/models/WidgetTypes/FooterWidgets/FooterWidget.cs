namespace Figlo.Shared.Models.WidgetTypes
{
    public class FooterWidget : Widget
    {
        public FooterWidget() { }

        public override async Task<string> RenderAsync(object clientData)
        {
            // Default footer widget implementation
            return await Task.FromResult(
                $"<div class='footer-widget'>{Content ?? "Footer content goes here."}</div>"
            );
        }
    }
}
