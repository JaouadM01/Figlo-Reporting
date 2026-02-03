using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class RecommendationWidget : UserInputWidget
    {
        public RecommendationWidget()
        {
            Position = new Position();
            AltText = "Reasoning Widget - Recommendation";
            IsEditable = true;
            Content =
                @"
                <div class='recommendation-widget'>
                    <div class='recommendation-title'>Aanbevelingen</div>
                    <div class='recommendation-content'>
                        {userContent}
                    </div>
                </div>";
            CustomCss =
                @"
                .recommendation-widget {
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
                .recommendation-title {
                    font-size: 13px;
                    font-weight: 600;
                    color: #1976D2;
                    margin: 0;
                    padding: 0 0 4px 0;
                    flex-shrink: 0;
                }
                .recommendation-content {
                    flex: 1;
                    color: #424242;
                    font-size: 12px;
                    line-height: 1.5;
                    overflow: auto;
                    width: 100%;
                    box-sizing: border-box;
                }
                .filled-recommendation {
                    background: rgba(255, 255, 255, 0.6);
                    padding: 6px;
                    margin: 0;
                    border-radius: 2px;
                }
                .recommendation-text {
                    color: #333;
                    margin: 0;
                    font-size: 12px;
                }
                .recommendation-list {
                    margin: 0;
                    padding-left: 16px;
                }
                .recommendation-list li {
                    margin: 2px 0;
                    color: #333;
                    font-size: 12px;
                }
                .recommendation-signature {
                    margin-top: 4px;
                    font-style: italic;
                    color: #666;
                    font-size: 10px;
                }
                .recommendation-input {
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
                .recommendation-textarea {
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
                .recommendation-textarea:focus {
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

            // Static PreviewHtml with example data
            PreviewHtml =
                @"<div class='recommendation-widget'>
                    <div class='recommendation-title'>Aanbevelingen</div>
                    <div class='recommendation-content'>
                        <div class='filled-recommendation'>
                            <div class='recommendation-text'>
                                <ul class='recommendation-list'>
                                    <li>Overweeg een hogere spaarquote voor pensioen.</li>
                                    <li>Bekijk mogelijkheden voor belastingvoordeel.</li>
                                </ul>
                            </div>
                        </div>
                    </div>
                </div>";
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
                    <div class='filled-recommendation'>
                        <div class='recommendation-text'>
                            {FormatUserInput(userInputs[Id])}
                        </div>
                    </div>";
                content = content.Replace("{userContent}", userContent);
            }
            else
            {
                // Geen user input - toon input field (voor preview mode)
                var inputField =
                    $@"
                    <div class='recommendation-input'>
                        <div class='input-instructions'>
                            <p>Voer hier uw aanbevelingen in voor de klant:</p>
                        </div>
                        <textarea 
                            id='widget-{Id}' 
                            name='widget-{Id}'
                            class='recommendation-textarea'
                            placeholder='Typ hier uw aanbevelingen...'
                            rows='1'
                            data-widget-type='reasoning'
                            data-widget-subtype='recommendation'></textarea>
                        <div class='input-help'>
                            <small>💡 Tip: Geef concrete, bruikbare aanbevelingen op basis van de financiële analyse</small>
                        </div>
                    </div>";
                content = content.Replace("{userContent}", inputField);
            }

            return await Task.FromResult(content);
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
                    <div class='filled-recommendation'>
                        <div class='recommendation-text'>
                            {FormatUserInput(userInputs[Id])}
                        </div>
                    </div>";

                content = content.Replace("{userContent}", userContent);
            }
            else
            {
                content = content.Replace("{userContent}", "<div class='filled-recommendation'><p><em>Geen aanbevelingen ingevuld</em></p></div>");
            }

            return await Task.FromResult($"<div class='reasoning-widget'>{content}</div>");
        }

        // Hulpmethode om user input te formatteren naar HTML
        private string FormatUserInput(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return "<p><em>Geen aanbevelingen ingevuld</em></p>";

            // Split op newlines en maak er lijst items van
            var lines = userInput.Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries
            );

            if (lines.Length == 1)
            {
                // Enkele regel - toon als paragraph
                return $"<p>{System.Web.HttpUtility.HtmlEncode(lines[0])}</p>";
            }
            else
            {
                // Meerdere regels - maak er een lijst van
                var listItems = string.Join(
                    "",
                    lines.Select(line =>
                        $"<li>{System.Web.HttpUtility.HtmlEncode(line.Trim())}</li>"
                    )
                );
                return $"<ul class='recommendation-list'>{listItems}</ul>";
            }
        }
    }
}
