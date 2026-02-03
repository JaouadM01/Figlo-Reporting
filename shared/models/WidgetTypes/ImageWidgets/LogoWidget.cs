using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class LogoWidget : ImageWidget
    {
        public LogoWidget()
        {
            Position = new Position();
            AltText = "Image Widget - Logo";
            IsEditable = true;
            Content =
                @"
                <div class='logo-widget'>
                    <div class='logo-container'>
                        {logoContent}
                    </div>
                    <div class='company-info'>
                        <div class='company-name'>{companyName}</div>
                    </div>
                </div>";
            CustomCss =
                @"
                .logo-widget {
                    display: flex;
                    align-items: center;
                    gap: 16px;
                    padding: 12px;
                    margin: 8px 0;
                }
                .logo-container {
                    flex-shrink: 0;
                }
                .company-logo {
                    max-width: 250px;
                    max-height: 80px;
                    object-fit: contain;
                    border-radius: 2px;
                }
                .company-info {
                    font-family: 'Segoe UI', sans-serif;
                }
                .company-name {
                    font-size: 16px;
                    font-weight: 600;
                    color: #1a1a1a;
                    line-height: 1.3;
                }";
            PreviewHtml = @"
                <div class='image-widget logo-widget no-data'>
                    <div class='no-data-message'>
                        <div class='logo-widget-title'>🏢 Logo Widget</div>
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
                    var logoContent = $"<img src='{ImageData}' alt='{AltText ?? "Logo"}' class='company-logo' />";
                    var content = Content ?? "";
                    content = content
                        .Replace("{logoContent}", logoContent)
                        .Replace("{companyName}", "Logo");
                    return await Task.FromResult($"<div class='image-widget'>{content}</div>");
                }

                // No ImageData provided - show empty state
                return await Task.FromResult(
                    @"
                    <div class='image-widget logo-widget no-data'>
                        <div class='no-data-message'>
                            <div class='logo-widget-title'>🏢 Logo Widget</div>
                            <p>Geen logo URL ingesteld</p>
                            <p><small>Voeg een logo URL in in het formulier</small></p>
                        </div>
                    </div>"
                );
            }
            catch (Exception ex)
            {
                return await Task.FromResult(
                    $"<div class='widget-error'>❌ Logo Widget Error: {ex.Message}</div>"
                );
            }
        }
    }
}
