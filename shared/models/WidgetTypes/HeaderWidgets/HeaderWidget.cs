namespace Figlo.Shared.Models.WidgetTypes
{
    public class HeaderWidget : Widget
    {
        public HeaderWidget() { }

        public override Task<string> RenderAsync(object clientData)
        {
            // Default header widget implementation
            return Task.FromResult(
                $"<div class='header-widget'>{Content ?? "Header content goes here."}</div>"
            );
        }
    }
}
