using System.Text;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class ChartPageBreakWidget : ChartWidget
    {
        public ChartPageBreakWidget()
        {
            Position = new Position();
            AltText = "Chart Widget - Table with Page Breaks";
            Content =
                @"<h2>Page Break After Every Row</h2>
            <table>
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Name</th>
                        <th>Description</th>
                    </tr>
                </thead>
                <tbody>
                    <div class='force-break'>
                        <tr>
                            <td>1</td>
                            <td>Item One</td>
                            <td>This row will appear on its own page.</td>
                        </tr>
                    </div>
                    <div class='force-break'>
                        <tr>
                            <td>2</td>
                            <td>Item Two</td>
                            <td>This row will also appear on its own page.</td>
                        </tr>
                    </div>
                    <div class='force-break'>
                        <tr>
                            <td>3</td>
                            <td>Item Three</td>
                            <td>Every row starts a new page.</td>
                        </tr>
                    </div>
                </tbody>
            </table>";

            CustomCss =
                @"table {
                    width: 100%;
                    border-collapse: collapse;
                }

                th,
                td {
                    border: 1px solid #333;
                    padding: 8px;
                }";

            PreviewHtml =
                @"<h2>Page Break After Every Row</h2>
                <table>
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Name</th>
                            <th>Description</th>
                        </tr>
                    </thead>
                    <tbody>
                        <div id='page-break-after: always;'>
                            <tr>
                                <td>1</td>
                                <td>Item One</td>
                                <td>This row will appear on its own page.</td>
                            </tr>
                        </div>
                        <div id='page-break-after: always;'>
                            <tr>
                                <td>2</td>
                                <td>Item Two</td>
                                <td>This row will also appear on its own page.</td>
                            </tr>
                        </div>
                        <div id='page-break-after: always;'>
                            <tr>
                                <td>3</td>
                                <td>Item Three</td>
                                <td>Every row starts a new page.</td>
                            </tr>
                        </div>
                    </tbody>
                </table>";
        }

        public override async Task<string> RenderAsync(object clientData)
        {
            return await Task.FromResult($"<div class='chart-widget'>{Content}</div>");
        }
    }
}
