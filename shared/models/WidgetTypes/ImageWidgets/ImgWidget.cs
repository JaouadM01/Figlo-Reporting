using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class ImgWidget : ImageWidget
    {
        public ImgWidget()
        {            Position = new Position();            AltText = "Image Widget - Img";
            IsEditable = true;
            Content =
                @"
                <div class='img-widget'>
                    <div class='img-container'>
                        {imgContent}
                    </div>
                </div>";
            CustomCss =
                @"
                .img-widget {
                    text-align: center;
                    margin: 12px 0;
                }
                .img-container {
                    display: inline-block;
                    max-width: 100%;
                    border-radius: 4px;
                    background: rgba(245, 249, 255, 0.5);
                    padding: 8px;
                }
                .img-image {
                    max-width: 100%;
                    height: auto;
                    border-radius: 4px;
                    display: block;
                }
                .img-widget.no-data {
                    padding: 24px;
                    background: rgba(255, 248, 225, 0.5);
                    border-radius: 4px;
                    color: #888;
                    font-size: 13px;
                }
                .no-data-message {
                    color: #777;
                    font-size: 14px;
                }
                .img-widget-title {
                    font-size: 16px;
                    font-weight: bold;
                    margin-bottom: 8px;
                }";
            PreviewHtml = @"
                <div class='image-widget img-widget no-data'>
                    <div class='no-data-message'>
                        <div class='img-widget-title'>🖼️ Image Widget</div>
                    </div>
                </div>";
        }

        public override async Task<string> RenderAsync(object clientData)
        {
            return await RenderAsync(clientData, null);
        }

        public override async Task<string> RenderAsync(
            object clientData,
            Dictionary<Guid, string>? userInputs
        )
        {
            try
            {
                // If ImageData is provided, use it directly
                if (!string.IsNullOrWhiteSpace(ImageData))
                {
                    var imgContent = $"<img src='{ImageData}' alt='{AltText ?? "Image"}' class='img-image' />";
                    var content = Content ?? "";
                    content = content.Replace("{imgContent}", imgContent);
                    return await Task.FromResult($"<div class='image-widget'>{content}</div>");
                }

                // No ImageData provided - show empty state
                return await Task.FromResult(
                    @"
                    <div class='image-widget img-widget no-data'>
                        <div class='no-data-message'>
                            <div class='img-widget-title'>🖼️ Image Widget</div>
                            <p>Geen image URL ingesteld</p>
                            <p><small>Voeg een image URL in in het formulier</small></p>
                        </div>
                    </div>"
                );
            }
            catch (Exception ex)
            {
                return await Task.FromResult(
                    $"<div class='widget-error'>❌ Image Widget Error: {ex.Message}</div>"
                );
            }
        }
    }
}
