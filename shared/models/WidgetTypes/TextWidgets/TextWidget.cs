namespace Figlo.Shared.Models.WidgetTypes
{
    public class TextWidget : Widget
    {
        public TextWidget() { }

        public override Task<string> RenderAsync(object clientData)
        {
            // Default text widget implementation
            return Task.FromResult($"<div class='text-widget'>{Content ?? ""}</div>");
        }
    }
}
