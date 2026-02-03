using System.Text.Json;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class BudgetOverviewWidget : ChartWidget
    {
        public BudgetOverviewWidget()
        {
            Position = new Position();
            AltText = "Chart Widget - Budget Overview";
            Content =
                @"
                <div class='budget-overview-card'>
                    <div class='budget-overview-title'>Budget Overzicht</div>
                    <div class='budget-columns'>
                        {budgetColumns}
                    </div>
                </div>";
            CustomCss =
                @"
                .budget-overview-card {
                    background: rgba(245, 249, 255, 0.6);
                    border-radius: 4px;
                    padding: 16px;
                    font-family: 'Segoe UI', sans-serif;
                    margin: 8px 0;
                }
                .budget-overview-title {
                    font-size: 16px;
                    font-weight: 600;
                    margin-bottom: 16px;
                    color: #1976D2;
                }
                .budget-columns {
                    display: flex;
                    gap: 16px;
                    justify-content: space-between;
                }
                .budget-column {
                    flex: 1;
                    background: rgba(255, 255, 255, 0.7);
                    border-radius: 4px;
                    padding: 12px;
                }
                .budget-column-title {
                    font-size: 14px;
                    font-weight: 600;
                    margin-bottom: 12px;
                    color: #333;
                    text-align: center;
                }
                .budget-item {
                    display: flex;
                    justify-content: space-between;
                    margin-bottom: 8px;
                    font-size: 14px;
                    color: #666;
                }
                .budget-total {
                    margin-top: 12px;
                    font-size: 15px;
                    font-weight: bold;
                    text-align: right;
                    color: #222;
                }";
            // Static PreviewHtml with example data
            PreviewHtml =
                @"<div class='chart-widget'>
                <div class='budget-overview-card'>
                    <div class='budget-overview-title'>Budget Overzicht</div>
                    <div class='budget-columns'>
                        <div class='budget-column income'>
                            <div class='budget-column-title'>Inkomsten</div>
                            <div class='budget-item'>
                                <span>Werk Inkomen</span>
                                <span>€58.000</span>
                            </div>
                            <div class='budget-item'>
                                <span>Pensioen</span>
                                <span>€15.000</span>
                            </div>
                            <div class='budget-item'>
                                <span>Overig</span>
                                <span>€2.000</span>
                            </div>
                            <div class='budget-total'>
                                <strong>Totaal: €75.000</strong>
                            </div>
                        </div>
                        
                        <div class='budget-column expenses'>
                            <div class='budget-column-title'>Uitgaven</div>
                            <div class='budget-item'>
                                <span>Totale Uitgaven</span>
                                <span>€35.000</span>
                            </div>
                            <div class='budget-item'>
                                <span>Hypotheek Kosten</span>
                                <span>€9.885</span>
                            </div>
                            <div class='budget-item'>
                                <span>Verzekeringen</span>
                                <span>€5.000</span>
                            </div>
                            <div class='budget-total savings'>
                                <strong>Maand Sparen: €3.333</strong>
                            </div>
                        </div>
                        
                        <div class='budget-column assets'>
                            <div class='budget-column-title'>Vermogen</div>
                            <div class='budget-item'>
                                <span>Totale Bezittingen</span>
                                <span>€250.000</span>
                            </div>
                            <div class='budget-item'>
                                <span>Onroerend Goed</span>
                                <span>€350.000</span>
                            </div>
                            <div class='budget-item'>
                                <span>Schulden</span>
                                <span>€24.000</span>
                            </div>
                            <div class='budget-total net-worth'>
                                <strong>Netto Vermogen: €226.000</strong>
                            </div>
                        </div>
                    </div>
                </div></div>";
        }

        public override async Task<string> RenderAsync(object clientData)
        {
            var content = Content ?? "";
            try
            {
                if (clientData != null)
                {
                    // Parse ClientFinancialData via JSON voor strongly-typed access
                    dynamic data = clientData;

                    // Extract financial values safely
                    decimal totalWorkIncome = data?.TotalWorkIncome ?? 0;
                    decimal totalPensions = data?.TotalPensions ?? 0;
                    decimal totalOtherIncome = data?.TotalOtherIncome ?? 0;
                    decimal totalExpenses = data?.TotalExpenses ?? 0;
                    decimal totalAssets = data?.TotalAssets ?? 0;
                    decimal totalLiabilities = data?.TotalLiabilities ?? 0;
                    decimal realEstatesValue = data?.RealEstatesValue ?? 0;
                    decimal mortgageCosts = data?.MortgageCosts ?? 0;
                    decimal totalInsurance = data?.TotalInsurance ?? 0;

                    // Calculate budget metrics
                    decimal totalIncome = totalWorkIncome + totalPensions + totalOtherIncome;
                    decimal netWorth = totalAssets - totalLiabilities;
                    decimal annualSavings = totalIncome - totalExpenses;
                    decimal monthlySavings = annualSavings / 12;

                    var budgetColumns =
                        $@"
                        <div class='budget-column income'>
                            <div class='budget-column-title'>Inkomsten</div>
                            <div class='budget-item'>
                                <span>Werk Inkomen</span>
                                <span>€{totalWorkIncome:N0}</span>
                            </div>
                            <div class='budget-item'>
                                <span>Pensioen</span>
                                <span>€{totalPensions:N0}</span>
                            </div>
                            <div class='budget-item'>
                                <span>Overig</span>
                                <span>€{totalOtherIncome:N0}</span>
                            </div>
                            <div class='budget-total'>
                                <strong>Totaal: €{totalIncome:N0}</strong>
                            </div>
                        </div>
                        
                        <div class='budget-column expenses'>
                            <div class='budget-column-title'>Uitgaven</div>
                            <div class='budget-item'>
                                <span>Totale Uitgaven</span>
                                <span>€{totalExpenses:N0}</span>
                            </div>
                            <div class='budget-item'>
                                <span>Hypotheek Kosten</span>
                                <span>€{mortgageCosts:N0}</span>
                            </div>
                            <div class='budget-item'>
                                <span>Verzekeringen</span>
                                <span>€{totalInsurance:N0}</span>
                            </div>
                            <div class='budget-total savings'>
                                <strong>Maand Sparen: €{monthlySavings:N0}</strong>
                            </div>
                        </div>
                        
                        <div class='budget-column assets'>
                            <div class='budget-column-title'>Vermogen</div>
                            <div class='budget-item'>
                                <span>Totale Bezittingen</span>
                                <span>€{totalAssets:N0}</span>
                            </div>
                            <div class='budget-item'>
                                <span>Onroerend Goed</span>
                                <span>€{realEstatesValue:N0}</span>
                            </div>
                            <div class='budget-item'>
                                <span>Schulden</span>
                                <span>€{totalLiabilities:N0}</span>
                            </div>
                            <div class='budget-total net-worth'>
                                <strong>Netto Vermogen: €{netWorth:N0}</strong>
                            </div>
                        </div>";

                    content = content.Replace("{budgetColumns}", budgetColumns);
                }
                else
                {
                    return await Task.FromResult(
                        @"
                        <div class='chart-widget budget-overview-card no-data'>
                            <div class='no-data-message'>
                                <div class='budget-overview-title'>Budget Overview Widget</div>
                                <p>Geen budget data beschikbaar</p>
                                <p><small>Verwacht: BudgetOverviews (list) met Category, Budgeted, Actual</small></p>
                            </div>
                        </div>"
                    );
                }

                return await Task.FromResult(content);
            }
            catch (Exception ex)
            {
                return await Task.FromResult(
                    $"<div class='widget-error'>Budget Overview Widget Error: {ex.Message} - ClientData type: {clientData?.GetType()?.Name ?? "null"}</div>"
                );
            }
        }

        private decimal GetDecimalValue(JsonElement data, string propertyName)
        {
            if (data.TryGetProperty(propertyName, out var property))
            {
                if (property.ValueKind == JsonValueKind.Number)
                {
                    return property.GetDecimal();
                }
            }
            return 0m;
        }
    }
}
