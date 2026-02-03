using System.Text;
using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class TableYearlyOverview : ChartWidget
    {
        public TableYearlyOverview()
        {
            Position = new Position();
            AltText = "Tabel Widget - Yearly Overview (Lange Tabel)";
            Content =
                @"
                <table class='yearly-table-widget'>
                    <thead>
                        <tr>
                            <th>Jaar</th>
                            <th>Vermogen</th>
                            <th>Inkomsten</th>
                            <th>Uitgaven</th>
                        </tr>
                    </thead>
                    <tbody>
                        {tableRows}
                    </tbody>
                </table>";
            CustomCss =
                @"
                .yearly-table-widget {
                    width: 100%;
                    border-collapse: collapse;
                    page-break-inside: auto;  /* Tabel mag over pagina's breken */
                    page-break-after: always; /* Forceert nieuwe pagina NA deze widget */
                }
                .yearly-table-widget th, .yearly-table-widget td {
                    border: 1px solid #ddd;
                    padding: 8px;
                    text-align: right;
                }
                .yearly-table-widget th {
                    background-color: #f2f2f2;
                    font-weight: bold;
                }
                .yearly-table-widget tr {
                    page-break-inside: avoid;  /* Voorkom breaks binnen rijen */
                    page-break-after: auto;
                }
                .income { color: #4CAF50; }  /* Groen voor income */
                .expenses { color: #F44336; }  /* Rood voor expenses */
                .networth { color: #1976D2; }  /* Blauw voor networth */";

            // Generate PreviewHtml with mock data
            var mockData = new
            {
                YearlyOverviews = new[]
                {
                    new
                    {
                        Year = 2022,
                        NetWorth = 150000m,
                        Income = 52000m,
                        Expenses = 22000m,
                    },
                    new
                    {
                        Year = 2023,
                        NetWorth = 165000m,
                        Income = 55000m,
                        Expenses = 23500m,
                    },
                    new
                    {
                        Year = 2024,
                        NetWorth = 180000m,
                        Income = 58000m,
                        Expenses = 25000m,
                    },
                    new
                    {
                        Year = 2025,
                        NetWorth = 195000m,
                        Income = 62000m,
                        Expenses = 27000m,
                    },
                    new
                    {
                        Year = 2026,
                        NetWorth = 210000m,
                        Income = 65000m,
                        Expenses = 28500m,
                    },
                },
            };
            PreviewHtml = RenderAsync(mockData).Result;
        }

        public override async Task<string> RenderAsync(object clientData)
        {
            try
            {
                if (clientData == null)
                {
                    return "<div class='table-widget no-data'><p>Geen data beschikbaar</p></div>";
                }

                dynamic data = clientData;

                // Convert to List to avoid dynamic LINQ issues
                var yearlyList = ((IEnumerable<dynamic>)data.YearlyOverviews).ToList();
                var yearlyOverviews = yearlyList.OrderBy(x => (int)x.Year).ToArray();

                if (yearlyOverviews.Length == 0)
                {
                    return "<div class='table-widget no-data'><p>Geen jaaroverzichten beschikbaar</p></div>";
                }

                // Bouw tabel rijen
                var rows = new StringBuilder();
                foreach (var year in yearlyOverviews)
                {
                    rows.Append(
                        $@"
                        <tr>
                            <td>{year.Year}</td>
                            <td class='networth'>€{year.NetWorth:N0}</td>
                            <td class='income'>€{year.Income:N0}</td>
                            <td class='expenses'>€{year.Expenses:N0}</td>
                        </tr>"
                    );
                }

                // Volledige tabel HTML
                var tableHtml =
                    $@"
                    <table class='yearly-table-widget'>
                        <thead>
                            <tr>
                                <th>Jaar</th>
                                <th>Vermogen</th>
                                <th>Inkomsten</th>
                                <th>Uitgaven</th>
                            </tr>
                        </thead>
                        <tbody>
                            {rows.ToString()}
                        </tbody>
                    </table>";

                return $"<div class='table-widget'>{tableHtml}</div>";
            }
            catch (Exception ex)
            {
                return $"<div class='table-widget error'>Fout: {ex.Message}</div>";
            }
        }
    }
}
