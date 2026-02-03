using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class ClientDataWidget : TextWidget
    {
        public ClientDataWidget()
        {
            Position = new Position();
            AltText = "Text Widget - Client Data";
            Content =
                @"
                <div class='client-data-card'>
                    <div class='client-data-title'>Client Information</div>
                    <div class='personal-info'>
                        <p>First Name: {Client.FirstName}</p>
                        <p>Surname: {Client.SurName}</p>
                        <p>Age: {Client.Age}</p>
                        <p>Address: {Client.Address}</p>
                        <p>City: {Client.City} ({Client.PostalCode})</p>
                        <p>Phone: {Client.Phone}</p>
                        <p>Email: {Client.Email}</p>
                        <p>Gender: {Client.Gender}</p>
                        <p>Marital Status: {Client.MaritalStatus}</p>
                        <p>Initials: {Client.Initials}</p>
                    </div>
                </div>";
            // Standard preview HTML with example data
            PreviewHtml =
                @"
                <div class='client-data-card'>
                    <div class='client-data-title'>Client Information</div>
                    <div class='personal-info'>
                        <p>First Name: Bartho</p>
                        <p>Surname: Alexander</p>
                        <p>Age: 35</p>
                        <p>Address: Voorbeeldstraat 123, 1234 AB Amsterdam</p>
                        <p>City: Amsterdam (1234AB)</p>
                        <p>Phone: +31 20 555 0123</p>
                        <p>Email: private.lease@example.com</p>
                        <p>Gender: Male</p>
                        <p>Marital Status: Single</p>
                        <p>Initials: B.A.</p>
                    </div>
                </div>";
            CustomCss =
                @"
                .client-data-card {
                    background: rgba(245, 249, 255, 0.6);
                    padding: 16px;
                    border-radius: 4px;
                    font-family: 'Segoe UI', sans-serif;
                    margin: 8px 0;
                }
                .client-data-title {
                    font-size: 15px;
                    font-weight: 600;
                    margin-bottom: 10px;
                    color: #1976D2;
                }
                .personal-info p {
                    margin: 5px 0;
                    font-size: 13px;
                    color: #424242;
                    line-height: 1.4;
                }";
        }

        public override async Task<string> RenderAsync(object clientData)
        {
            var content = Content ?? "";
            try
            {
                // Use exact TestData.json property paths - follows Figlo naming convention
                dynamic data = clientData;
                string clientFirstName = data?.Client?.FirstName ?? "";
                string clientSurName = data?.Client?.SurName ?? "";
                string clientInitials = data?.Client?.Initials ?? "";
                string clientAddress = data?.Client?.Address ?? "";
                string clientCity = data?.Client?.City ?? "";
                string clientPostalCode = data?.Client?.PostalCode ?? "";
                string clientPhone = data?.Client?.Phone?.ToString() ?? "";
                string clientEmail = data?.Client?.Email ?? "";
                string clientGender = data?.Client?.Gender ?? "";
                string clientMaritalStatus = data?.Client?.MaritalStatus?.ToString() ?? "";
                string clientAge = data?.Client?.Age?.ToString() ?? "";

                content = content
                    .Replace("{Client.FirstName}", clientFirstName)
                    .Replace("{Client.SurName}", clientSurName)
                    .Replace("{Client.Initials}", clientInitials)
                    .Replace("{Client.Address}", clientAddress)
                    .Replace("{Client.City}", clientCity)
                    .Replace("{Client.PostalCode}", clientPostalCode)
                    .Replace("{Client.Phone}", clientPhone)
                    .Replace("{Client.Email}", clientEmail)
                    .Replace("{Client.Gender}", clientGender)
                    .Replace("{Client.MaritalStatus}", clientMaritalStatus)
                    .Replace("{Client.Age}", clientAge);

                return await Task.FromResult(content); // Content already includes wrapper
            }
            catch
            {
                return await Task.FromResult(Content ?? ""); // Return content as-is (already includes wrapper)
            }
        }
    }
}
