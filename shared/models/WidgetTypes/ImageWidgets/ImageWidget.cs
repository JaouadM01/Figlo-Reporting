namespace Figlo.Shared.Models.WidgetTypes
{
    public class ImageWidget : Widget
    {
        public ImageWidget() { }

        public override async Task<string> RenderAsync(object clientData)
        {
            // Default image widget implementation
            return await Task.FromResult(
                $"<div class='image-widget'>{Content ?? "Image content goes here."}</div>"
            );
        }
    }
}
