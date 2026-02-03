using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class YearlyNetWorths : ChartWidget
    {
        public YearlyNetWorths()
        {
            Position = new Position();
            AltText = "Chart Widget - Yearly Net Worth Trend (Line Chart)";
            Content =
                @"
                <div class='yearly-networth-chart'>
                    <div class='yearly-networth-header'>
                        <div class='yearly-networth-title'>💰 Vermogensontwikkeling</div>
                        <div class='yearly-networth-subtitle'>Verwachte vermogensprognose tot 2075</div>
                    </div>
                    <div class='chart-container'>
                        <canvas id='netWorthChart'></canvas>
                    </div>
                    <div class='chart-footer'>
                        <span class='chart-note'>📊 Trends gebaseerd op huishoudens-, beleggings- en pensioensgegevens</span>
                    </div>
                </div>
                {chartScript}";
            CustomCss =
                @"
                .yearly-networth-chart {
                    margin: 0;
                    padding: 0;
                    border: none;
                    background: transparent;
                    box-shadow: none;
                    width: 100%;
                    height: 100%;
                    display: flex;
                    flex-direction: column;
                    box-sizing: border-box;
                    overflow: hidden;
                    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
                }
                .yearly-networth-header {
                    flex-shrink: 0;
                    padding: 8px 0 4px 0;
                    border-bottom: 1px solid rgba(25, 118, 210, 0.15);
                }
                .yearly-networth-title {
                    font-size: 13px;
                    font-weight: 700;
                    margin: 0;
                    padding: 0;
                    color: #1976D2;
                    line-height: 1.3;
                }
                .yearly-networth-subtitle {
                    font-size: 10px;
                    color: #888;
                    margin: 2px 0 0 0;
                    padding: 0;
                    line-height: 1.2;
                }
                .chart-container {
                    flex: 1;
                    width: 100%;
                    position: relative;
                    background: white;
                    border-radius: 0;
                    border: none;
                    padding: 4px;
                    box-sizing: border-box;
                    min-height: 0;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    overflow: hidden;
                }
                #netWorthChart {
                    width: 100%;
                    height: 100%;
                    max-width: 100%;
                }
                .chart-footer {
                    flex-shrink: 0;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    padding: 4px 0 0 0;
                    border-top: 1px solid rgba(25, 118, 210, 0.15);
                    min-height: 0;
                }
                .chart-note {
                    font-size: 9px;
                    color: #aaa;
                    font-style: italic;
                    line-height: 1.2;
                    margin: 0;
                    padding: 0;
                }";
            PreviewHtml =
                $@"
                <div class='chart-widget'>
                    <div class='yearly-networth-chart'>
                        <div class='yearly-networth-title'>💰 Vermogensontwikkeling</div>
                        <div class='chart-container' style='background: linear-gradient(180deg, #f8fbff 0%, #eef5ff 100%); border: 1px solid #c5d9f1; border-radius: 6px; padding: 20px; text-align: center; min-height: 320px; display: flex; flex-direction: column; justify-content: center;'>
                            <div style='margin-bottom: 16px;'>
                                <div style='font-size: 24px; font-weight: 600; color: #1976D2; margin-bottom: 4px;'>€ 2.500.000+</div>
                                <div style='font-size: 12px; color: #666;'>Vermogensprognose 2075</div>
                            </div>
                            <div style='display: flex; gap: 12px; justify-content: center; flex-wrap: wrap; margin-bottom: 12px;'>
                                <div style='background: white; padding: 10px 16px; border-radius: 4px; border: 1px solid #ddd;'>
                                    <div style='font-size: 11px; color: #999;'>2025</div>
                                    <div style='font-size: 14px; font-weight: 600; color: #1976D2;'>€ 850K</div>
                                </div>
                                <div style='background: white; padding: 10px 16px; border-radius: 4px; border: 1px solid #ddd;'>
                                    <div style='font-size: 11px; color: #999;'>2050</div>
                                    <div style='font-size: 14px; font-weight: 600; color: #1976D2;'>€ 1.8M</div>
                                </div>
                                <div style='background: white; padding: 10px 16px; border-radius: 4px; border: 1px solid #ddd;'>
                                    <div style='font-size: 11px; color: #999;'>2075</div>
                                    <div style='font-size: 14px; font-weight: 600; color: #1976D2;'>€ 2.5M+</div>
                                </div>
                            </div>
                            <p style='color: #999; margin: 8px 0 0 0; font-size: 12px;'>📊 Line Chart: Jaarlijkse Networth Trend (2022-2075)</p>
                        </div>
                    </div>
                </div>";
        }

        public override async Task<string> RenderAsync(object clientData)
        {
            try
            {
                if (clientData == null)
                {
                    System.Console.WriteLine("🔴 YearlyNetWorths: clientData is NULL");
                    return await Task.FromResult(
                        @"<div class='chart-widget yearly-overview no-data'>
                            <div class='no-data-message'>
                                <div class='yearly-overview-title'>📊 Jaarlijks Vermogen</div>
                                <p>Geen data beschikbaar</p>
                            </div>
                        </div>"
                    );
                }

                dynamic data = clientData;
                
                System.Console.WriteLine($"🔵 YearlyNetWorths RenderAsync called with data type: {data?.GetType().Name}");

                // Convert to List to avoid dynamic LINQ issues
                var yearlyList = ((IEnumerable<dynamic>)data.YearlyOverviews).ToList();
                System.Console.WriteLine($"✅ YearlyNetWorths: Found {yearlyList.Count} yearly overviews");

                // Get ALL years, sorted chronologically
                var yearlyOverviews = yearlyList.OrderBy(x => (int)x.Year).ToArray();

                // Build arrays for Chart.js
                var years = yearlyOverviews.Select(y => (int)y.Year).ToList();
                var netWorths = yearlyOverviews.Select(y => (decimal)y.NetWorth).ToList();

                // Serialize to JSON
                var yearsJson = System.Text.Json.JsonSerializer.Serialize(years);
                var netWorthsJson = System.Text.Json.JsonSerializer.Serialize(netWorths);

                var chartScript = $@"
                    <script src='https://cdn.jsdelivr.net/npm/chart.js@3.9.1/dist/chart.min.js'></script>
                    <script>
                        function initChart(retryCount = 0) {{
                            var canvas = document.getElementById('netWorthChart');
                            console.log('[Chart.js] Canvas element found:', !!canvas);
                            
                            // Canvas not found - might not be rendered yet, retry
                            if (!canvas) {{
                                if (retryCount < 20) {{ // Retry up to 20 times = 2 seconds
                                    console.log('[Chart.js] Canvas not found yet, retrying... (attempt ' + (retryCount + 1) + ')');
                                    setTimeout(() => initChart(retryCount + 1), 100);
                                }} else {{
                                    console.error('[Chart.js] Canvas element netWorthChart NOT FOUND after 20 retries');
                                }}
                                return;
                            }}
                            
                            // Canvas found, but Chart.js not loaded yet - wait for it
                            if (typeof Chart === 'undefined') {{
                                if (retryCount < 30) {{ // Retry up to 30 times = 3 seconds
                                    console.log('[Chart.js] Chart.js not available yet, retrying... (attempt ' + (retryCount + 1) + ')');
                                    setTimeout(() => initChart(retryCount + 1), 100);
                                }} else {{
                                    console.error('[Chart.js] Chart.js library not loaded after 30 retries');
                                }}
                                return;
                            }}
                            
                            // Both canvas and Chart.js ready - create chart
                            try {{
                                var ctx = canvas.getContext('2d');
                                if (!ctx) {{
                                    console.error('[Chart.js] Failed to get 2D context');
                                    return;
                                }}
                                
                                console.log('[Chart.js] Creating chart with ' + {yearsJson}.length + ' data points');
                                
                                new Chart(ctx, {{
                                    type: 'line',
                                    data: {{
                                        labels: {yearsJson},
                                        datasets: [{{
                                            label: 'Vermogen (€)',
                                            data: {netWorthsJson},
                                            borderColor: '#1976D2',
                                            backgroundColor: 'rgba(25, 118, 210, 0.1)',
                                            fill: true,
                                            tension: 0.4,
                                            pointRadius: 3
                                        }}]
                                    }},
                                    options: {{
                                        responsive: true,
                                        maintainAspectRatio: false,
                                        plugins: {{
                                            legend: {{ display: true, position: 'top' }}
                                        }},
                                        scales: {{
                                            y: {{
                                                beginAtZero: false,
                                                ticks: {{
                                                    callback: function(value) {{
                                                        return '€' + value.toLocaleString('nl-NL');
                                                    }}
                                                }}
                                            }}
                                        }}
                                    }}
                                }});
                                console.log('[Chart.js] Chart created successfully');
                            }} catch(e) {{
                                console.error('[Chart.js] Error creating chart:', e.message);
                            }}
                        }}
                        
                        console.log('[Chart.js] Script loaded');
                        // Start initialization attempts immediately
                        initChart();
                    </script>";

                var content = Content ?? "";
                System.Console.WriteLine($"📝 YearlyNetWorths: Original Content length: {content.Length}, Contains chartScript placeholder: {content.Contains("{chartScript}")}");
                
                content = content.Replace("{chartScript}", chartScript);
                
                // Canvas element MUST have explicit width/height attributes for Chart.js to render
                content = content.Replace(
                    "<canvas id='netWorthChart'></canvas>",
                    "<canvas id='netWorthChart' width='700' height='400'></canvas>"
                );
                
                System.Console.WriteLine($"✏️ YearlyNetWorths: After injection - Final length: {content.Length}, Contains <script>: {content.Contains("<script")}");

                return await Task.FromResult($"<div class='chart-widget'>{content}</div>");
            }
            catch (Exception ex)
            {
                return await Task.FromResult(
                    $@"<div class='chart-widget yearly-overview error'>
                        <div class='error-message'>
                            <div class='yearly-overview-title'>❌ Data Parsing Fout</div>
                            <p>{ex.Message}</p>
                        </div>
                    </div>"
                );
            }
        }
    }
}
