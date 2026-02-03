using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class CustomTextWidget : UserInputWidget
    {
        public CustomTextWidget()
        {
            Position = new Position();
            AltText = "Text Widget - Custom Text";
            Content =
                @"
                <div class='custom-text-widget'>
                    <div class='custom-text-content'>
                        {customContent}
                    </div>
                </div>";
            CustomCss =
                @"
                .custom-text-widget {
                    width: 100%;
                    height: 100%;
                    display: flex;
                    flex-direction: column;
                    align-items: stretch;
                    justify-content: stretch;
                    background: linear-gradient(135deg, #f5f9ff 0%, #e8f1ff 100%);
                    padding: 8px;
                    margin: 0;
                    border-radius: 4px;
                    box-sizing: border-box;
                    overflow: hidden;
                }
                .custom-text-content {
                    flex: 1;
                    color: #424242;
                    font-size: 12px;
                    line-height: 1.5;
                    overflow: auto;
                    width: 100%;
                    box-sizing: border-box;
                }
                .filled-custom-text {
                    background: rgba(255, 255, 255, 0.6);
                    padding: 8px;
                    margin: 0;
                    border-radius: 2px;
                }
                .custom-text-body {
                    color: #333;
                    margin: 0;
                    font-size: 12px;
                }
                .custom-text-widget p {
                    margin: 4px 0;
                    color: #333;
                    font-size: 12px;
                }
                .custom-text-widget strong {
                    font-weight: 600;
                    color: #1976D2;
                }
                .custom-text-widget em {
                    font-style: italic;
                    color: #666;
                }
                .custom-text-input {
                    display: flex;
                    flex-direction: column;
                    gap: 4px;
                    width: 100%;
                    height: 100%;
                    background: transparent;
                    padding: 0;
                    margin: 0;
                    box-sizing: border-box;
                }
                .input-instructions {
                    margin: 0;
                    padding: 0;
                    color: #666;
                    font-size: 11px;
                    flex-shrink: 0;
                }
                .input-instructions p {
                    margin: 0;
                    padding: 0;
                }
                .custom-text-textarea {
                    flex: 1;
                    width: 100%;
                    min-height: 30px;
                    padding: 6px;
                    background: white;
                    border: 1px solid #d1dce6;
                    border-radius: 2px;
                    font-family: 'Segoe UI', sans-serif;
                    font-size: 11px;
                    resize: none;
                    box-sizing: border-box;
                    overflow: auto;
                }
                .custom-text-textarea:focus {
                    outline: none;
                    background: #fafbff;
                    border-color: #ff9800;
                }
                .input-help {
                    margin: 0;
                    padding: 0;
                    color: #999;
                    font-size: 9px;
                    flex-shrink: 0;
                }";

            // Generate PreviewHtml with mock data
            var mockData = new { };
            var mockUserInputs = new Dictionary<Guid, string>
            {
                { Id, "Dit is een voorbeeld van aangepaste tekst." },
            };
            PreviewHtml = RenderAsync(mockData, mockUserInputs).Result;
        }

        public override async Task<string> RenderAsync(
            object clientData,
            Dictionary<Guid, string>? userInputs
        )
        {
            var content = Content ?? "";

            // Als userInputs beschikbaar en niet leeg: toon geformateerde waarde
            // Anders: toon invoerveld
            if (userInputs?.ContainsKey(Id) == true && !string.IsNullOrWhiteSpace(userInputs[Id]))
            {
                // Toon geformateerde user input (voor PDF rendering)
                var userContent =
                    $@"
                    <div class='filled-custom-text'>
                        <div class='custom-text-body'>
                            {FormatUserInput(userInputs[Id])}
                        </div>
                    </div>";
                content = content.Replace("{customContent}", userContent);
            }
            else
            {
                // Geen user input - toon input field (voor preview mode)
                var inputField =
                    $@"
                    <div class='custom-text-input'>
                        <div class='input-instructions'>
                            <p>Voer hier uw tekst in:</p>
                        </div>
                        <textarea 
                            id='widget-{Id}' 
                            name='widget-{Id}'
                            class='custom-text-textarea'
                            placeholder='Typ hier uw tekst...'
                            rows='1'
                            data-widget-type='userinput'
                            data-widget-subtype='customtext'></textarea>
                        <div class='input-help'>
                            <small>💡 Tip: Je kunt meerdere paragrafen invoeren</small>
                        </div>
                    </div>";
                content = content.Replace("{customContent}", inputField);
            }

            return await Task.FromResult($"<div class='text-widget'>{content}</div>");
        }

        // Separate method voor PDF rendering (als nodig)
        public async Task<string> RenderForPdfAsync(
            object clientData,
            Dictionary<Guid, string>? userInputs
        )
        {
            var content = Content ?? "";

            if (userInputs?.ContainsKey(Id) == true && !string.IsNullOrWhiteSpace(userInputs[Id]))
            {
                var userContent =
                    $@"
                    <div class='filled-custom-text'>
                        <div class='custom-text-body'>
                            {FormatUserInput(userInputs[Id])}
                        </div>
                    </div>";

                content = content.Replace("{customContent}", userContent);
            }
            else
            {
                content = content.Replace("{customContent}", "<div class='filled-custom-text'><p><em>Geen tekst ingevuld</em></p></div>");
            }

            return await Task.FromResult($"<div class='text-widget'>{content}</div>");
        }

        // Hulpmethode om user input te formatteren naar HTML
        private string FormatUserInput(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return "<p><em>Geen tekst ingevuld</em></p>";

            // Split op double newlines (paragrafen)
            var paragraphs = userInput.Split(
                new[] { "\r\n\r\n", "\n\n" },
                StringSplitOptions.RemoveEmptyEntries
            );

            if (paragraphs.Length == 1)
            {
                // Enkele paragraaf
                return $"<p>{System.Web.HttpUtility.HtmlEncode(paragraphs[0]).Replace("\n", "<br>")}</p>";
            }
            else
            {
                // Meerdere paragrafen
                var paragraphHtml = string.Join(
                    "",
                    paragraphs.Select(para =>
                        $"<p>{System.Web.HttpUtility.HtmlEncode(para.Trim()).Replace("\n", "<br>")}</p>"
                    )
                );
                return paragraphHtml;
            }
        }
    }
}
