namespace Figlo.Shared.Models.WidgetTypes
{
    public class ChartWidget : Widget
    {
        public ChartWidget() { }

        public override async Task<string> RenderAsync(object clientData)
        {
            // Default chart widget implementation
            return await Task.FromResult(
                $"<div class='chart-widget'>{Content ?? "Chart content goes here."}</div>"
            );
        }
    }
}
