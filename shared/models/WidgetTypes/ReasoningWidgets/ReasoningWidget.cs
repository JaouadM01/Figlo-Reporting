namespace Figlo.Shared.Models.WidgetTypes
{
    public class ReasoningWidget : Widget
    {
        public ReasoningWidget() { }

        public override async Task<string> RenderAsync(object clientData)
        {
            // Default reasoning widget implementation
            return await Task.FromResult(
                $"<div class='reasoning-widget'>{Content ?? "Reasoning content goes here."}</div>"
            );
        }
    }
}
