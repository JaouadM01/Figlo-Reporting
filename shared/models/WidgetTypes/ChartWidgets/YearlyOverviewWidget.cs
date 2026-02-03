using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class YearlyOverviewWidget : ChartWidget
    {
        public YearlyOverviewWidget()
        {
            Position = new Position();
            AltText = "Chart Widget - Yearly Overview";

            Content =
                @"
                <div class='yearly-overview-card'>
                    <div class='yearly-overview-title'>Yearly Overview</div>
                    <div class='yearly-columns'>
                        {yearlyColumns}
                    </div>
                </div>";

            CustomCss =
                @"
                .yearly-overview-card {
                    border-radius: 4px;
                    padding: 16px;
                    background: rgba(245, 249, 255, 0.6);
                    font-family: 'Segoe UI', sans-serif;
                    margin: 8px 0;
                }
                .yearly-overview-title {
                    font-size: 16px;
                    font-weight: 600;
                    margin-bottom: 12px;
                    color: #1976D2;
                }
                .yearly-columns {
                    display: flex;
                    gap: 12px;
                }
                .year-column {
                    background: rgba(255, 255, 255, 0.7);
                    border-radius: 4px;
                    padding: 12px;
                    flex: 1;
                }
                .yearly-overview-yeartitle {
                    font-size: 14px;
                    font-weight: 600;
                    margin-bottom: 8px;
                    color: #333;
                }
                .year-details .label {
                    display: block;
                    font-size: 12px;
                    color: #888;
                }
                .year-details .amount {
                    font-size: 13px;
                    font-weight: bold;
                    margin-bottom: 8px;
                }
                .income {
                    color: #4CAF50;
                }
                .expenses {
                    color: #F44336;
                }
                .result.positive {
                    color: #4CAF50;
                }
                .result.negative {
                    color: #F44336;
                }
                .divider {
                    border-top: 1px solid #eee;
                    margin: 8px 0;
                }";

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
                },
            };
            PreviewHtml = RenderAsync(mockData).Result;
        }

        public override async Task<string> RenderAsync(object clientData)
        {
            try
            {
                var content = Content ?? "";

                // Mock data for when no real data is provided
                var mockYearlyColumns =
                    @"
                        <div class='year-column'>
                            <div class='yearly-overview-yeartitle'>Jaar 2022</div>
                            <div class='year-details'>
                                <div class='value-section'>
                                    <span class='label'>Vermogen</span>
                                    <span class='amount value'>€150.000</span>
                                </div>
                                <div class='income-section'>
                                    <span class='label'>Inkomsten</span>
                                    <span class='amount income'>€52.000</span>
                                </div>
                                <div class='expenses-section'>
                                    <span class='label'>Uitgaven</span>
                                    <span class='amount expenses'>€22.000</span>
                                </div>
                                <div class='divider'></div>
                                <div class='result-section positive'>
                                    <span class='label'>Resultaat</span>
                                    <span class='amount result'>+€30.000</span>
                                </div>
                            </div>
                        </div>
                        <div class='year-column'>
                            <div class='yearly-overview-yeartitle'>Jaar 2023</div>
                            <div class='year-details'>
                                <div class='value-section'>
                                    <span class='label'>Vermogen</span>
                                    <span class='amount value'>€165.000</span>
                                </div>
                                <div class='income-section'>
                                    <span class='label'>Inkomsten</span>
                                    <span class='amount income'>€55.000</span>
                                </div>
                                <div class='expenses-section'>
                                    <span class='label'>Uitgaven</span>
                                    <span class='amount expenses'>€23.500</span>
                                </div>
                                <div class='divider'></div>
                                <div class='result-section positive'>
                                    <span class='label'>Resultaat</span>
                                    <span class='amount result'>+€31.500</span>
                                </div>
                            </div>
                        </div>
                        <div class='year-column'>
                            <div class='yearly-overview-yeartitle'>Jaar 2024</div>
                            <div class='year-details'>
                                <div class='value-section'>
                                    <span class='label'>Vermogen</span>
                                    <span class='amount value'>€180.000</span>
                                </div>
                                <div class='income-section'>
                                    <span class='label'>Inkomsten</span>
                                    <span class='amount income'>€58.000</span>
                                </div>
                                <div class='expenses-section'>
                                    <span class='label'>Uitgaven</span>
                                    <span class='amount expenses'>€25.000</span>
                                </div>
                                <div class='divider'></div>
                                <div class='result-section positive'>
                                    <span class='label'>Resultaat</span>
                                    <span class='amount result'>+€33.000</span>
                                </div>
                            </div>
                        </div>";

                var yearlyColumns = mockYearlyColumns;

                // Try to use real data if available
                if (clientData != null)
                {
                    try
                    {
                        dynamic data = clientData;
                        var yearlyOverviews = data.YearlyOverviews;

                        // If YearlyOverviews is not directly on data, try data.Client.YearlyOverviews
                        if (yearlyOverviews == null && data.Client != null)
                        {
                            yearlyOverviews = data.Client.YearlyOverviews;
                        }

                        if (yearlyOverviews != null)
                        {
                            var yearlyList = ((IEnumerable<dynamic>)yearlyOverviews).ToList();
                            if (yearlyList.Count > 0)
                            {
                                yearlyColumns = "";
                                var yearlyItems = yearlyList
                                    .OrderByDescending(x => (int)x.Year)
                                    .Take(4)
                                    .OrderBy(x => (int)x.Year);

                                foreach (var year in yearlyItems)
                                {
                                    var result = (decimal)year.Income - (decimal)year.Expenses;
                                    var resultClass = result >= 0 ? "positive" : "negative";
                                    var resultSign = result >= 0 ? "+" : "-";

                                    yearlyColumns +=
                                        $@"
                        <div class='year-column'>
                            <div class='yearly-overview-yeartitle'>Jaar {year.Year}</div>
                            <div class='year-details'>
                                <div class='value-section'>
                                    <span class='label'>Vermogen</span>
                                    <span class='amount value'>€{year.NetWorth:N0}</span>
                                </div>
                                <div class='income-section'>
                                    <span class='label'>Inkomsten</span>
                                    <span class='amount income'>€{year.Income:N0}</span>
                                </div>
                                <div class='expenses-section'>
                                    <span class='label'>Uitgaven</span>
                                    <span class='amount expenses'>€{year.Expenses:N0}</span>
                                </div>
                                <div class='divider'></div>
                                <div class='result-section {resultClass}'>
                                    <span class='label'>Resultaat</span>
                                    <span class='amount result'>{resultSign}€{Math.Abs(result):N0}</span>
                                </div>
                            </div>
                        </div>";
                                }
                            }
                        }
                    }
                    catch
                    {
                        // If real data fails, just use mock data
                    }
                }

                content = content.Replace("{yearlyColumns}", yearlyColumns);
                return await Task.FromResult(content);
            }
            catch (Exception ex)
            {
                return await Task.FromResult(
                    $@"<div class='error'>Error rendering YearlyOverviewWidget: {ex.Message}</div>"
                );
            }
        }
    }
}
