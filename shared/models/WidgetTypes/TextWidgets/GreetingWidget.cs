using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class GreetingWidget : TextWidget
    {
        public GreetingWidget()
        {
            Position = new Position();
            AltText = "Text Widget - Greeting";
            Content =
                @"<div class='text-widget'><p class='greeting'>Welkom {Client.Surname}! Leuk dat u er bent.</p></div>";
            CustomCss =
                @"
                .text-widget {
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    width: 100%;
                    height: 100%;
                    margin: 0;
                    padding: 0;
                }
                .greeting {
                    font-family: 'Segoe UI', sans-serif;
                    font-size: 16px;
                    font-weight: 500;
                    color: #424242;
                    margin: 0;
                    padding: 0;
                    line-height: 1.5;
                    text-align: center;
                }";
            // Standard preview HTML without dynamic rendering
            PreviewHtml =
                @"<div class='text-widget'><p class='greeting'>Welkom Mr. Alexander! Leuk dat u er bent.</p></div>";
        }

        public override async Task<string> RenderAsync(object clientData)
        {
            var content = Content ?? "";
            try
            {
                // Handle both old PersonalDetails format and new full clientData format
                dynamic data = clientData;
                string fullName = "Guest";

                // Extract exact Client.Name from TestData.json
                if (data?.Client != null)
                {
                    string gender = data.Client.Gender?.ToString() ?? "Male";
                    string surname = data.Client.SurName?.ToString() ?? "";
                    if (gender == "Male")
                    {
                        fullName = $"Mr. {surname}";
                    }
                    else
                    {
                        fullName = $"Ms. {surname}";
                    }
                }

                content = content.Replace("{Client.Surname}", fullName);
                return await Task.FromResult(content); // Content already includes .text-widget wrapper
            }
            catch
            {
                return await Task.FromResult(Content ?? ""); // Return content as-is (already has wrapper)
            }
        }
    }
}
