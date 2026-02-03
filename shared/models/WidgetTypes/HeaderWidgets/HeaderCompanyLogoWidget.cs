using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class HeaderCompanyLogoWidget : HeaderWidget
    {
        public HeaderCompanyLogoWidget()
        {
            Position = new Position();
            AltText = $"Company Logo Widget";
            IsEditable = false;
            Content =
                @"
                <div class='header-company-logo-widget'>
                    <div class='logo-container'>
                        <img src='company-logo.png' alt='Company Logo' class='company-logo' />
                    </div>
                </div>";
            PreviewHtml =
                @"
                <div class='header-company-logo-widget'>
                    <div class='logo-container'>
                        <img src='https://via.placeholder.com/250x80/0066cc/ffffff?text=VITEC+ADVIES' alt='Vitec Adviesgroep' class='company-logo' />
                    </div>
                </div>";
            CustomCss =
                @"
                .header-company-logo-widget {
                    display: flex;
                    align-items: center;
                    padding: 8px 16px;
                    background: rgba(245, 249, 255, 0.3);
                }
                .logo-container {
                    display: flex;
                    align-items: center;
                }
                .company-logo {
                    max-height: 60px;
                    max-width: 250px;
                    object-fit: contain;
                    border-radius: 2px;
                }";
        }

        public override async Task<string> RenderAsync(object renderData)
        {
            try
            {
                if (renderData == null)
                {
                    return await Task.FromResult(
                        @"
                        <div class='header-company-logo-widget no-data'>
                            <div class='no-data-message'>
                                <div class='header-company-logo-widget-title'>🏢 Company Logo Widget</div>
                                <p>Geen render data beschikbaar</p>
                            </div>
                        </div>"
                    );
                }

                Console.WriteLine("Render data: " + JsonSerializer.Serialize(renderData));

                object clientObj = null;
                object companyObj = null;

                var type = renderData.GetType();
                var clientProp = type.GetProperty("Client");
                if (clientProp != null)
                {
                    clientObj = clientProp.GetValue(renderData, null);
                    var clientType = clientObj?.GetType();
                    var companyProp = clientType?.GetProperty("Company");
                    if (companyProp != null)
                    {
                        companyObj = companyProp.GetValue(clientObj, null);
                    }
                }

                if (companyObj == null)
                {
                    throw new Exception("Client.Company object ontbreekt in render data.");
                }

                var companyType = companyObj.GetType();
                var nameProp = companyType.GetProperty("Name");
                var logoProp = companyType.GetProperty("LogoUrl");
                string companyName = nameProp?.GetValue(companyObj, null)?.ToString();
                string logoUrl = logoProp?.GetValue(companyObj, null)?.ToString();

                if (string.IsNullOrEmpty(companyName) || string.IsNullOrEmpty(logoUrl))
                {
                    throw new Exception("Company Name or LogoUrl is missing in Client.Company.");
                }

                Content = (Content ?? "")
                    .Replace("company-logo.png", logoUrl)
                    .Replace("Company Logo", companyName);

                return await Task.FromResult($"<div class='text-widget'>{Content}</div>");
            }
            catch (Exception ex)
            {
                return await Task.FromResult(
                    $"<div class='widget-error'>Company Logo Widget Error: {ex.Message}</div>"
                );
            }
        }
    }
}
