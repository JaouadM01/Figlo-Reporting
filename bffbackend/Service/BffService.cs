using System.Collections;
using System.Text;
using System.Text.Json;
using AutoMapper;
using Bffbackend.Models;
using Figlo_Connections_Manager.Business;
using Figlo_Connections_Manager.Interfaces;
using Figlo.Shared.DTOs;
using Figlo.Shared.Models;
using Figlo.Shared.models.Configuration;
using Figlo.Shared.Models.WidgetTypes;
using FluentResults;
using IronPdf;
using IronPdf.Rendering;

namespace Bffbackend.Services
{
    public interface IBffService
    {
        Task<Result<TemplateDto>> FetchTemplateFromRbAsync(Guid templateId);
        Task<Result<ClientFinancialData>> FetchClientDataFromBlAsync(Guid clientId);
        Task<Result<FilledTemplate>> MergeTemplateWithData(
            TemplateDto template,
            ClientFinancialData clientData,
            Dictionary<Guid, string> userInputs = null
        );
        Task<Result<bool>> ValidateFilledTemplate(FilledTemplate filledTemplate);
        string SendToFrontend(FilledTemplate filledTemplate);
        Task<Result<FilledTemplate>> GetFilledTemplateAsync(
            Guid clientId,
            Guid templateId,
            Dictionary<Guid, string> userInputs = null
        );
        Task<Result<FilledTemplate>> GetFilledPreviewTemplateAsync(
            TemplateDto template,
            Guid clientId,
            Dictionary<Guid, string> userInputs = null
        );
        Task<Result<byte[]>> GetGeneratedPDF(FilledTemplate filledTemplate);
        Task<Result<List<ClientFinancialData>>> FetchAllClientTestDataAsync();
        Task<Result<TemplateDto>> FilterTemplateSectionsAndPagesAsync(
            Guid templateId,
            List<Guid> selectedSectionIds,
            List<Guid> selectedPageIds
        );
        Task<Result<dynamic>> FigloBusinessConnectionTestAsync();
        Task<Result<dynamic>> ListFigloBusinessClientMethodsAsync();
        Task<Result<ClientFinancialData>> GetClientFinancialDataTestAsync();
    }

    /*
    Logging usecases:
        _LogError: critical errors(Db crash or Mapping null or exceptions)
        _LogWarning: non critical issues (missing data, non blocking)
        _LogInformation: general information (start/end of processes, important steps)
    
    Why removed exceptions?
        Using FluentResults to handle errors gracefully without throwing exceptions for expected failures.
        This improves performance and makes error handling more explicit.
    
    Why no try-catch in every method?
        Centralized error handling at higher levels (e.g., controller) to avoid repetitive try-catch blocks.
        Only catch exceptions where specific handling is needed.
    */
    public class BffService : IBffService
    {
        private readonly HttpClient _httpClient;
        private readonly IMapper _mapper;
        private readonly string _testDataPath;
        private readonly ILogger<BffService> _logger;
        private readonly FigloConfiguration _figloConfiguration;
        private readonly IFigloServiceProvider _figloServiceProvider;

        public BffService(
            ILogger<BffService> logger,
            HttpClient httpClient,
            IMapper mapper,
            FigloConfiguration figloConfiguration,
            IFigloServiceProvider figloServiceProvider
        )
        {
            _logger = logger;
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(figloConfiguration.BackendUrl);
            _mapper = mapper;
            _figloConfiguration = figloConfiguration;
            _figloServiceProvider = figloServiceProvider;

            // Determine correct path to TestData.json (works in both dev and production)
            var baseDirectory = AppContext.BaseDirectory;
            _testDataPath = Path.Combine(baseDirectory, "Data", "TestData.json");

            // If the path doesn't exist, try relative to current directory
            if (!File.Exists(_testDataPath))
            {
                _testDataPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "Data",
                    "TestData.json"
                );
            }

            _logger.LogInformation("TestData path resolved to: {TestDataPath}", _testDataPath);
        }

        public async Task<Result<TemplateDto>> FetchTemplateFromRbAsync(Guid templateId)
        {
            var response = await _httpClient.GetAsync($"api/Templates/{templateId}");
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogInformation(
                    "Failed to fetch template from RB. StatusCode: {StatusCode}, TemplateId: {TemplateId}",
                    response.StatusCode,
                    templateId
                );
                return Result.Fail<TemplateDto>("Failed to fetch template from RB.");
            }

            var dto = await response.Content.ReadFromJsonAsync<TemplateDto>();
            if (dto == null)
            {
                return Result.Fail<TemplateDto>("Fetched template is null.");
            }
            return Result.Ok(dto);
        }

        public async Task<Result<ClientFinancialData>> FetchClientDataFromBlAsync(Guid clientId)
        {
            if (clientId == Guid.Parse("11111111-0000-0000-0000-111111111111"))
            {
                var clientData = await GetClientFinancialDataTestAsync();
                return Result.Ok(clientData.Value);
            }
            
            if (!File.Exists(_testDataPath))
                return Result.Fail<ClientFinancialData>("testdata file not found");
            
            var json = await File.ReadAllTextAsync(_testDataPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
            var clients = JsonSerializer.Deserialize<List<ClientFinancialData>>(json, options);
            
            if (clients == null)
                return Result.Fail<ClientFinancialData>("No valid client array in testdata file.");

            var data = clients.FirstOrDefault(c => c.ClientId == clientId);
            if (data == null)
                return Result.Fail<ClientFinancialData>($"Client with id {clientId} not found in testdata.");

            return Result.Ok(data);
        }

        public async Task<Result<FilledTemplate>> MergeTemplateWithData(
            TemplateDto template,
            ClientFinancialData clientData,
            Dictionary<Guid, string> userInputs = null
        )
        {
            _logger.LogInformation(
                "🎯 Starting MergeTemplateWithData: Template={TemplateName} (ID: {TemplateId}), Client ID: {ClientId}",
                template?.Name,
                template?.Id,
                clientData?.ClientId
            );

            // Proper validation - belangrijk voor debugging!
            if (template == null)
                return Result.Fail<FilledTemplate>("Template is null");
            if (clientData == null)
                return Result.Fail<FilledTemplate>("Client data is null");
            if (template.Sections == null)
                return Result.Fail<FilledTemplate>("Sections is null");
            if (clientData.Client == null)
                return Result.Fail<FilledTemplate>("Client is null");

            _logger.LogInformation(
                "✓ Validation passed. Client: {FirstName} {LastName}, Sections: {SectionCount}",
                clientData.Client.FirstName,
                clientData.Client.SurName,
                template.Sections.Count
            );

            // Create filled template
            var filledTemplate = new FilledTemplate
            {
                TemplateId = template.Id ?? Guid.Empty,
                ClientId = clientData.ClientId,
                Name = template.Name,
                CustomCss = template.CustomCss,
                Sections = template.Sections,
            };

            // Process each widget - simple but with proper null checks
            foreach (var section in filledTemplate.Sections)
            {
                if (section.Pages == null || section.Pages.Count == 0)
                    return Result.Fail<FilledTemplate>($"Section {section.Id} heeft geen pages");

                foreach (var page in section.Pages)
                {
                    if (page.Widgets == null || page.Widgets.Count == 0)
                        return Result.Fail<FilledTemplate>($"Page {page.Id} heeft geen widgets");

                    foreach (var widget in page.Widgets)
                    {
                        if (widget == null)
                            return Result.Fail<FilledTemplate>("Widget is null");

                        try
                        {
                            _logger.LogInformation(
                                "🔄 Rendering widget: {WidgetType} (ID: {WidgetId}) on page {PageTitle}",
                                widget.WidgetType,
                                widget.Id,
                                page.Title
                            );

                            _logger.LogDebug("  [1] Starting widget mapping...");
                            var widgetInstance = _mapper.Map<Widget>(widget);

                            if (widgetInstance == null)
                            {
                                _logger.LogError(
                                    "❌ [CRITICAL] Widget mapping returned NULL for type {WidgetType}! Cannot proceed.",
                                    widget.WidgetType
                                );
                                return Result.Fail<FilledTemplate>(
                                    $"Onbekend widget type: {widget.WidgetType} (WidgetId: {widget.Id})"
                                );
                            }

                            _logger.LogDebug(
                                "  [2] ✓ Widget mapped successfully to type: {MappedType}",
                                widgetInstance.GetType().Name
                            );

                            // --- Altijd deze properties uit de DTO overnemen ---
                            widgetInstance.IsEditable = widget.IsEditable;
                            widgetInstance.PageId = page.Id.Value; // pageId is never null here
                            if (widget.Position != null)
                            {
                                widgetInstance.Position = new Position
                                {
                                    X = widget.Position.X,
                                    Y = widget.Position.Y,
                                    Width = widget.Position.Width,
                                    Height = widget.Position.Height,
                                    ZIndex = widget.Position.ZIndex,
                                };
                            }

                            // 🎯 TOC Widget krijgt template + clientdata
                            object renderData = clientData;
                            if (
                                widgetInstance is TocWidget
                                || widgetInstance is FooterWidget
                                || widgetInstance is HeaderWidget
                            )
                            {
                                renderData = new { Template = template, Client = clientData };
                                _logger.LogDebug(
                                    "  [3] ℹ️ Special widget detected (TOC/Header/Footer), passing Template + Client data"
                                );
                            }
                            else
                            {
                                _logger.LogDebug("  [3] ℹ️ Regular widget, using client data only");
                            }

                            // Set the template content (widgets always have content from template)
                            widgetInstance.Content = widget.Content;
                            _logger.LogDebug("  [4] 📝 Widget content set from template");

                            // If widget is a UserInputWidget, pass userInputs
                            if (widgetInstance is UserInputWidget)
                            {
                                _logger.LogDebug(
                                    "  [5a] 💬 UserInputWidget detected, calling RenderAsync with userInputs"
                                );
                                widgetInstance.Content = await widgetInstance.RenderAsync(
                                    renderData,
                                    userInputs
                                );
                            }
                            else
                            {
                                _logger.LogDebug(
                                    "  [5b] ⚙️ Regular widget, calling RenderAsync with render data"
                                );
                                widgetInstance.Content = await widgetInstance.RenderAsync(
                                    renderData
                                );
                            }

                            // Verify rendered content
                            if (string.IsNullOrWhiteSpace(widgetInstance.Content))
                            {
                                _logger.LogWarning(
                                    "  [6] ⚠️ WARNING: Widget {WidgetType} (ID: {WidgetId}) rendered to EMPTY content!",
                                    widget.WidgetType,
                                    widget.Id
                                );
                            }
                            else
                            {
                                _logger.LogInformation(
                                    "  [6] ✅ Widget {WidgetType} rendered successfully ({ContentLength} chars, first 100 chars: {ContentPreview})",
                                    widget.WidgetType,
                                    widgetInstance.Content.Length,
                                    widgetInstance.Content.Length > 100
                                        ? widgetInstance.Content.Substring(0, 100) + "..."
                                        : widgetInstance.Content
                                );
                            }

                            // Update de widget content in de filled template
                            widget.Content = widgetInstance.Content;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(
                                ex,
                                "❌ [EXCEPTION] Error rendering widget {WidgetType} (WidgetId: {WidgetId}): {ExceptionMessage}\n{StackTrace}",
                                widget.WidgetType,
                                widget.Id,
                                ex.Message,
                                ex.StackTrace
                            );
                            // Simple error fallback - helpful for debugging
                            widget.Content =
                                $"<div class='widget-error'>Widget {widget.WidgetType} error: {ex.Message}</div>";
                        }
                    }
                }
            }

            // Sorteer alle pages binnen elke section op PageNumber (na rendering)
            foreach (var section in filledTemplate.Sections)
            {
                if (section.Pages != null)
                    section.Pages = section.Pages.OrderBy(p => p.PageNumber).ToList();
            }

            // Sorteer sections op het laagste paginanummer van hun pages
            filledTemplate.Sections = filledTemplate
                .Sections.OrderBy(s =>
                    s.Pages != null && s.Pages.Any() ? s.Pages.Min(p => p.PageNumber) : int.MaxValue
                )
                .ToList();

            // Final logging - summary of what was generated
            var totalWidgets =
                filledTemplate
                    .Sections?.SelectMany(s => s.Pages ?? new List<PageDto>())
                    .SelectMany(p => p.Widgets ?? new List<WidgetDto>())
                    .Count() ?? 0;
            _logger.LogInformation(
                "✅ MergeTemplateWithData completed successfully. Total sections: {SectionCount}, Total pages: {PageCount}, Total widgets: {WidgetCount}",
                filledTemplate.Sections?.Count ?? 0,
                filledTemplate.Sections?.SelectMany(s => s.Pages ?? new List<PageDto>()).Count()
                    ?? 0,
                totalWidgets
            );

            return Result.Ok(filledTemplate);
        }

        public async Task<Result<bool>> ValidateFilledTemplate(FilledTemplate filledTemplate)
        {
            // Basic template checks
            if (filledTemplate == null)
                return Result.Fail<bool>("Filled template is null").IsFailed;
            if (filledTemplate.TemplateId == Guid.Empty)
                return Result.Fail<bool>("TemplateId is null").IsFailed;
            if (filledTemplate.ClientId == Guid.Empty)
                return Result.Fail<bool>("ClientId is null").IsFailed;
            if (filledTemplate.Sections == null || !filledTemplate.Sections.Any())
                return Result.Fail<bool>("Template has no sections").IsFailed;

            // Haal widget names één keer op via backend API
            var response = await _httpClient.GetAsync("api/Templates/Widget-Names");
            response.EnsureSuccessStatusCode();
            var widgetNames = await response.Content.ReadFromJsonAsync<List<string>>();

            // Section validation
            foreach (var section in filledTemplate.Sections)
            {
                if (section == null)
                    return Result.Fail<bool>("Section is null").IsFailed;
                if (section.Id == Guid.Empty)
                    return Result.Fail<bool>("Section has no valid Id").IsFailed;

                if (string.IsNullOrWhiteSpace(section.Title))
                    return Result
                        .Fail<bool>($"Section is missing a name (SectionId: {section.Id})")
                        .IsFailed;

                if (section.Pages == null || section.Pages.Count == 0)
                    return Result
                        .Fail<bool>(
                            $"Section '{section.Title}' has no pages (SectionId: {section.Id})"
                        )
                        .IsFailed;

                // Page validation
                foreach (var page in section.Pages)
                {
                    if (page == null)
                        return Result
                            .Fail<bool>($"Page is null in section '{section.Title}'")
                            .IsFailed;

                    if (page.Id == Guid.Empty)
                        return Result
                            .Fail<bool>($"Page has no valid Id in section '{section.Title}'")
                            .IsFailed;

                    if (string.IsNullOrWhiteSpace(page.Title))
                        return Result
                            .Fail<bool>(
                                $"Page is missing a title (PageId: {page.Id}, Section: {section.Title})"
                            )
                            .IsFailed;

                    if (page.Widgets == null || !page.Widgets.Any())
                        return Result
                            .Fail<bool>($"Page '{page.Title}' has no widgets (PageId: {page.Id})")
                            .IsFailed;

                    // Widget validation
                    foreach (var widget in page.Widgets)
                    {
                        if (widget == null)
                            return Result
                                .Fail<bool>($"Widget is null in page '{page.Title}'")
                                .IsFailed;

                        if (widget.Id == Guid.Empty)
                            return Result
                                .Fail<bool>($"Widget has no valid Id (Page: {page.Title})")
                                .IsFailed;

                        // Check if widget type is valid
                        if (!widgetNames.Contains(widget.WidgetType))
                            return Result
                                .Fail<bool>(
                                    $"Unknown widget type: {widget.WidgetType} (WidgetId: {widget.Id})"
                                )
                                .IsFailed;

                        // Validate that content is not error content
                        if (
                            !string.IsNullOrEmpty(widget.Content)
                            && widget.Content.Contains("widget-error")
                        )
                        {
                            return Result
                                .Fail<bool>(
                                    $"Widget '{widget.WidgetType}' contains error content (WidgetId: {widget.Id}, Page: {page.Title}, widget content: {widget.Content})"
                                )
                                .IsFailed;
                        }
                    }
                }
            }

            return true;
        }

        public string SendToFrontend(FilledTemplate filledTemplate)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(filledTemplate, options);
        }

        public async Task<Result<FilledTemplate>> GetFilledTemplateAsync(
            Guid clientId,
            Guid templateId,
            Dictionary<Guid, string> userInputs = null
        )
        {
            var template = await FetchTemplateFromRbAsync(templateId);
            if (template.IsFailed)
                return Result.Fail<FilledTemplate>(template.Errors);
            var clientData = await FetchClientDataFromBlAsync(clientId);
            if (clientData.IsFailed)
                return Result.Fail<FilledTemplate>(clientData.Errors);
            var mergeResult = await MergeTemplateWithData(
                template.Value,
                clientData.Value,
                userInputs
            );
            if (mergeResult.IsFailed)
                return Result.Fail<FilledTemplate>(mergeResult.Errors);

            var validateResult = await ValidateFilledTemplate(mergeResult.Value);
            if (validateResult.IsFailed)
                return Result.Fail<FilledTemplate>(validateResult.Errors);
            return Result.Ok(mergeResult.Value);
        }

        public async Task<Result<FilledTemplate>> GetFilledPreviewTemplateAsync(
            TemplateDto template,
            Guid clientId,
            Dictionary<Guid, string> userInputs = null
        )
        {
            var clientData = await FetchClientDataFromBlAsync(clientId);
            if (clientData.IsFailed)
                return Result.Fail<FilledTemplate>(clientData.Errors);
            var filledTemplate = await MergeTemplateWithData(
                template,
                clientData.Value,
                userInputs
            );
            if (filledTemplate.IsFailed)
                return Result.Fail<FilledTemplate>(filledTemplate.Errors);
            var validateResult = await ValidateFilledTemplate(filledTemplate.Value);
            if (validateResult.IsFailed)
                return Result.Fail<FilledTemplate>(validateResult.Errors);

            return Result.Ok(filledTemplate.Value);
        }

        // Iron PDF Methods
        public async Task IronPDFCheck()
        {
            License.LicenseKey =
                "IRONSUITE.ERIK.KOOPMANS.VITECSOFTWARE.COM.7428-ECF509EA60-CPEOWO6TQTPX24-XTGJMKH4FBEU-KY3ICURW7HJW-4COZCXZZRVUR-HNPSOPCNFU6S-26JMJN56FZD7-7ESY7U-T7J4JLEN4QKQUA-DEPLOYMENT.TRIAL-ENEHX6.TRIAL.EXPIRES.19.FEB.2026";
            bool result = License.IsValidLicense(License.LicenseKey);
            bool is_licensed = License.IsLicensed;
            _logger.LogInformation(
                "IronPDF License valid: {IsValid}, IsLicensed: {IsLicensed}",
                result,
                is_licensed
            );
        }

        public async Task<Result<byte[]>> GetGeneratedPDF(FilledTemplate filledTemplate)
        {
            await IronPDFCheck();
            
            try
            {
                if (filledTemplate == null)
                    return Result.Fail<byte[]>("FilledTemplate is null");

                if (filledTemplate.Sections == null || filledTemplate.Sections.Count == 0)
                    return Result.Fail<byte[]>("FilledTemplate has no sections");

                ChromePdfRenderer renderer = new ChromePdfRenderer();

                renderer.RenderingOptions = new ChromePdfRenderOptions
                {
                    CssMediaType = PdfCssMediaType.Print,
                    TableOfContents = TableOfContentsTypes.Basic,
                    PaperSize = PdfPaperSize.A4,
                };

                // === Globale header/footer instellen ===
                var headerWidget = filledTemplate
                    .Sections.SelectMany(s => s.Pages)
                    .SelectMany(p => p.Widgets)
                    .FirstOrDefault(w =>
                        w.WidgetType.StartsWith("Header", StringComparison.OrdinalIgnoreCase)
                    );

                // HEADER setup
                string headerHtml = "";
                if (headerWidget != null && !string.IsNullOrWhiteSpace(headerWidget.Content))
                {
                    if (!string.IsNullOrWhiteSpace(headerWidget.CustomCss))
                        headerHtml += $"<style>{headerWidget.CustomCss}</style>";
                    headerHtml += headerWidget.Content;
                }
                else
                {
                    headerHtml =
                        $"<div style='text-align:center; padding:10px; font-weight:bold; height:100px; border:1px solid black;'>Offerte • {DateTime.Today:dd-MM-yyyy}</div>";
                }

                renderer.RenderingOptions.HtmlHeader = new HtmlHeaderFooter
                {
                    HtmlFragment = headerHtml,
                    MaxHeight = HtmlHeaderFooter.FragmentHeight,
                    Spacing = 6,
                    DrawDividerLine = true,
                };

                renderer.RenderingOptions.HtmlFooter = new HtmlHeaderFooter
                {
                    HtmlFragment =
                        @"
                        <footer style='height:100px; display:flex; align-items:center; justify-content:center; border-top:1px solid #e0e0e0; background:#fafbfc;'>
                            <div style='width:100%; text-align:center; font-size:12pt; color:#333; font-family:Segoe UI,Arial,sans-serif; letter-spacing:0.5px;'>
                                <span style='font-weight:500;'>Pagina <span style='color:#1976d2;'>{page}</span> van <span style='color:#1976d2;'>{total-pages}</span></span>
                            </div>
                        </footer>",
                    MaxHeight = HtmlHeaderFooter.FragmentHeight,
                    Spacing = 6,
                    DrawDividerLine = true,
                };

                var templateCss = filledTemplate?.CustomCss ?? "";
                var resetCss =
                    "html,body{margin:0;padding:0;} body{font-family: 'Segoe UI', Tahoma, Geneva, Verdana, Arial, sans-serif;}";
                var aggregatedWidgetCss = string.Empty;

                // === Build HTML with flow-based rendering (geen absolute positioning) ===
                var bodyContent = new StringBuilder();
                var pageCount = 0;

                foreach (var section in filledTemplate.Sections)
                {
                    foreach (var page in section.Pages.OrderBy(p => p.PageNumber))
                    {
                        pageCount++;

                        // Voeg TOC placeholder na eerste pagina in
                        if (pageCount == 2)
                        {
                            bodyContent.AppendLine("<div id='ironpdf-toc'></div>");
                        }

                        // Pagina-wrapper met page-break-after
                        bodyContent.AppendLine(
                            $"<div class='page-wrapper' data-page-number='{pageCount}'>"
                        );

                        // Render alle widgets in flow-based layout
                        // IMPORTANT: Sort to ensure correct order: SectionTitleWidget first, then PageTitleWidget,
                        // then other widgets by their Y position (top to bottom)
                        var widgetsOnPage = page
                            .Widgets.Where(w =>
                                w.WidgetType?.IndexOf("header", StringComparison.OrdinalIgnoreCase)
                                    < 0
                                && w.WidgetType?.IndexOf(
                                    "footer",
                                    StringComparison.OrdinalIgnoreCase
                                ) < 0
                            )
                            .OrderBy(w =>
                            {
                                // Priority: SectionTitleWidget first, then PageTitleWidget, then others
                                if (w.WidgetType?.Contains("SectionTitleWidget") == true)
                                    return (0, w.Position?.Y ?? 0);
                                if (w.WidgetType?.Contains("PageTitleWidget") == true)
                                    return (1, w.Position?.Y ?? 0);
                                // All other widgets by Y position (top to bottom)
                                return (2, w.Position?.Y ?? 0);
                            })
                            .ToList();

                        for (int widgetIndex = 0; widgetIndex < widgetsOnPage.Count; widgetIndex++)
                        {
                            var widget = widgetsOnPage[widgetIndex];
                            var contentHtml = widget?.Content ?? string.Empty;
                            var widgetClass =
                                widget?.Id != null ? $"widget widget-{widget.Id}" : "widget";
                            var pos = widget?.Position;

                            // Build inline styles voor flow-based layout
                            string inlineStyles = "";
                            if (pos != null)
                            {
                                if (pos.Width != 0)
                                    inlineStyles += $"width:{pos.Width}px;";

                                if (pos.Height != 0)
                                    inlineStyles += $"min-height:{pos.Height}px;";

                                // NO Y margin for first widget - header is already rendered separately via HtmlHeader
                                // This prevents gaps between header (100px) and first content widget
                            }

                            // Flow-based: geen position absolute, widgets volgen normal document flow
                            if (!string.IsNullOrEmpty(inlineStyles))
                            {
                                bodyContent.AppendLine(
                                    $"<div class='{widgetClass}' style=\"{inlineStyles}\">{contentHtml}</div>"
                                );
                            }
                            else
                            {
                                bodyContent.AppendLine(
                                    $"<div class='{widgetClass}'>{contentHtml}</div>"
                                );
                            }

                            // Scope widget CSS met widget class selector
                            if (widget?.Id != null && !string.IsNullOrWhiteSpace(widget?.CustomCss))
                            {
                                var scopedCss = PrefixCssWithWidgetClass(
                                    widget.CustomCss,
                                    widget.Id.ToString()
                                );
                                aggregatedWidgetCss += scopedCss + "\n";
                            }
                        }

                        bodyContent.AppendLine("</div>"); // Einde page-wrapper
                    }
                }

                var fullHtml =
                    $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='utf-8'>
                        <style>
                            {resetCss}
                            {templateCss}
                            {aggregatedWidgetCss}
                            
                            /* Flow-based layout: widgets volgen natural document flow */
                            .widget {{
                                margin: 0;
                                padding: 0;
                                box-sizing: border-box;
                                page-break-inside: avoid;
                            }}
                            
                            .page-wrapper {{
                                page-break-after: always;
                                page-break-inside: avoid;
                                min-height: 1px;
                            }}
                            
                            /* Print-specific regels */
                            @media print {{
                                .widget {{
                                    page-break-inside: avoid !important;
                                    orphans: 2;
                                    widows: 2;
                                }}
                                table {{
                                    page-break-inside: auto !important;
                                }}
                                tr {{
                                    page-break-inside: avoid !important;
                                    page-break-after: always !important;
                                }}
                                .page-wrapper {{
                                    page-break-after: always !important;
                                }}
                            }}
                        </style>
                    </head>
                    <body>
                        {bodyContent}
                    </body>
                    </html>";

                var finalPdf = renderer.RenderHtmlAsPdf(fullHtml);
                return Result.Ok(finalPdf.BinaryData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating PDF: {Message}", ex.Message);
                return Result.Fail<byte[]>($"PDF generation failed: {ex.Message}");
            }
        }

        public async Task<Result<List<ClientFinancialData>>> FetchAllClientTestDataAsync()
        {
            if (!File.Exists(_testDataPath))
                return Result.Fail<List<ClientFinancialData>>("Testdata-bestand niet gevonden.");

            var json = await File.ReadAllTextAsync(_testDataPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
            var clients = JsonSerializer.Deserialize<List<ClientFinancialData>>(json, options);
            if (clients == null)
                return Result.Fail<List<ClientFinancialData>>(
                    "Geen geldige client array in testdata bestand."
                );

            return Result.Ok(clients);
        }

        public async Task<Result<TemplateDto>> FilterTemplateSectionsAndPagesAsync(
            Guid templateId,
            List<Guid> selectedSectionIds,
            List<Guid> selectedPageIds
        )
        {
            if (templateId == Guid.Empty)
                return Result.Fail<TemplateDto>("TemplateId is empty");

            if (selectedSectionIds == null || selectedSectionIds.Count == 0)
                return Result.Fail<TemplateDto>("SelectedSectionIds is null or empty");

            if (selectedPageIds == null || selectedPageIds.Count == 0)
                return Result.Fail<TemplateDto>("SelectedPageIds is null or empty");

            var template = await FetchTemplateFromRbAsync(templateId);
            if (template == null)
                return Result.Fail<TemplateDto>("Template not found in RB");

            // Filter sections
            var filteredSections = template
                .Value.Sections.Where(s => selectedSectionIds.Contains(s.Id ?? Guid.Empty))
                .ToList();

            // Binnen elke section, filter pages
            foreach (var section in filteredSections)
            {
                section.Pages = section
                    .Pages.Where(p => selectedPageIds.Contains(p.Id ?? Guid.Empty))
                    .ToList();
            }

            // Update template with filtered sections
            template.Value.Sections = filteredSections;

            return Result.Ok(template.Value);
        }

        /// <summary>
        /// Prefixes CSS selectors with .widget so template-level CSS applies to all widgets.
        /// Example: "color: red; .title { font-weight: bold; }" becomes ".widget { color: red; } .widget .title { font-weight: bold; }"
        /// </summary>
        /// <summary>
        /// Prefixes CSS selectors with a widget class to scope the styles to a specific widget.
        /// Example: "color: red; .title { font-weight: bold; }" becomes ".widget-{id} { color: red; } .widget-{id} .title { font-weight: bold; }"
        /// </summary>
        private string PrefixCssWithWidgetClass(string css, string widgetId)
        {
            if (string.IsNullOrWhiteSpace(css))
                return "";

            var prefix = $".widget-{widgetId}";
            var result = new StringBuilder();

            try
            {
                // Split by closing brace to find CSS blocks
                var blocks = css.Split('}');

                foreach (var block in blocks)
                {
                    if (string.IsNullOrWhiteSpace(block))
                        continue;

                    var parts = block.Split('{');

                    if (parts.Length == 2)
                    {
                        // This is a proper CSS rule: selector { declarations }
                        var selectors = parts[0].Trim();
                        var declarations = parts[1].Trim();

                        if (
                            !string.IsNullOrWhiteSpace(selectors)
                            && !string.IsNullOrWhiteSpace(declarations)
                        )
                        {
                            // Split multiple selectors (comma-separated)
                            var selectorList = selectors
                                .Split(',')
                                .Select(s => s.Trim())
                                .Where(s => !string.IsNullOrWhiteSpace(s))
                                .ToList();

                            if (selectorList.Count > 0)
                            {
                                // Prefix each selector with the widget class
                                var prefixedSelectors = selectorList
                                    .Select(sel => sel == "&" ? prefix : $"{prefix} {sel}")
                                    .ToList();

                                result.Append(string.Join(", ", prefixedSelectors));
                                result.Append(" { ");
                                result.Append(declarations);
                                result.Append(" }\n");
                            }
                        }
                    }
                    else if (parts.Length == 1 && !string.IsNullOrWhiteSpace(parts[0]))
                    {
                        // This might be bare CSS declarations without a selector (shouldn't happen in proper CSS)
                        // Add it scoped to the widget
                        var content = parts[0].Trim();
                        if (!string.IsNullOrWhiteSpace(content) && content.Contains(":"))
                        {
                            result.Append($"{prefix} {{ {content} }}\n");
                        }
                    }
                }

                return result.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Error prefixing CSS for widget {widgetId}: {ex.Message}");
                // Return original CSS if parsing fails
                return css;
            }
        }

        public async Task<Result<dynamic>> ListFigloBusinessClientMethodsAsync()
        {
            try
            {
                _logger.LogInformation("📋 Listing all available FigloBusinessClient methods...");

                var businessClientType = _figloServiceProvider.BusinessClient.GetType();
                var methods = businessClientType.GetMethods(
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance
                );

                var methodList = new List<string>();
                foreach (var method in methods.OrderBy(m => m.Name))
                {
                    // Skip inherited Object methods
                    if (method.DeclaringType?.Name == "Object")
                        continue;

                    var parameters = string.Join(
                        ", ",
                        method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}")
                    );

                    var signature = $"{method.ReturnType.Name} {method.Name}({parameters})";
                    methodList.Add(signature);

                    _logger.LogInformation("  ✓ {MethodSignature}", signature);
                }

                return Result.Ok<dynamic>(
                    new { AvailableMethods = methodList, Count = methodList.Count }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error listing methods: {Message}", ex.Message);
                return Result.Fail<dynamic>(ex.Message);
            }
        }

        /*
        Suggested method call sequences figlo manager:
        1. GetClientFileSummary(clientFileId)           → ClientDetails basics
        2. FetchClientFile(clientFileId)                → Complete ClientDetails
        3. GetAnalysisSummaries(clientFileId)           → Get analysisId
        4. GetMultipleYearsOverviews(params)            → YearlyOverviews list
        5. CalculateHousingCosts(params)                → MortgageCosts detail
        6. GetBudgetOverview(params)                    → Income/Expense breakdown
        7. GetCards(params)                             → Loans list
        */

        public async Task<Result<dynamic>> FigloBusinessConnectionTestAsync()
        {
            try
            {
                _logger.LogInformation("🔵 FigloExample: Starting Figlo connection test...");

                var clientFileSummary =
                    _figloServiceProvider.BusinessClient.FetchClientFileSummariesPaginated(
                        new Figlo_Connections_Manager.Business.FetchClientFileSummariesPaginatedSettings()
                        {
                            PageNumber = 0,
                            PageSize = 1,
                        }
                    );

                if (
                    clientFileSummary?.ClientFileSummaries == null
                    || !clientFileSummary.ClientFileSummaries.Any()
                )
                {
                    _logger.LogWarning("⚠️ FigloExample: No client file summaries found");
                    return Result.Fail<dynamic>("No client file summaries found");
                }

                var firstSummary = clientFileSummary.ClientFileSummaries.First();
                _logger.LogInformation(
                    "✅ FigloExample: Successfully fetched client file summary - ClientFileId: {ClientFileId}",
                    firstSummary.ClientFileId
                );

                var calculatedResult = _figloServiceProvider.BusinessClient.CalculateSimulationById(
                    firstSummary.ClientFileId,
                    0,
                    firstSummary.RootSimId,
                    Guid.Empty,
                    null,
                    OverviewType.All,
                    out var summary
                );

                _logger.LogInformation(
                    "✅ FigloExample: Successfully calculated simulation - Result type: {ResultType}",
                    calculatedResult?.GetType().Name ?? "null"
                );

                // Extract structure for both client info and portfolio data
                var clientStructure = ExtractObjectStructure(firstSummary);
                var portfolioStructure = ExtractObjectStructure(calculatedResult);

                var combinedResult = new
                {
                    ClientInfo = clientStructure,
                    Portfolio = portfolioStructure,
                };

                _logger.LogInformation(
                    "📊 Figlo Structure: {StructureJson}",
                    System.Text.Json.JsonSerializer.Serialize(
                        (object)combinedResult,
                        new System.Text.Json.JsonSerializerOptions { WriteIndented = true }
                    )
                );

                return Result.Ok<dynamic>(combinedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ FigloExample: Error connecting to Figlo services - {ExceptionMessage}",
                    ex.Message
                );
                return Result.Fail<dynamic>(ex.Message);
            }
        }

        public async Task<Result<ClientFinancialData>> GetClientFinancialDataTestAsync()
        {
            try
            {
                _logger.LogInformation(
                    "📊 Fetching client financial data (TEST) with first test client..."
                );

                // 1. Fetch first client from paginated list
                var clientFileSummary =
                    _figloServiceProvider.BusinessClient.FetchClientFileSummariesPaginated(
                        new Figlo_Connections_Manager.Business.FetchClientFileSummariesPaginatedSettings()
                        {
                            PageNumber = 0,
                            PageSize = 1,
                        }
                    );

                if (
                    clientFileSummary?.ClientFileSummaries == null
                    || !clientFileSummary.ClientFileSummaries.Any()
                )
                {
                    _logger.LogWarning("❌ No client file summaries found");
                    return Result.Fail<Figlo.Shared.Models.ClientFinancialData>(
                        "No client file summaries found"
                    );
                }

                var firstSummary = clientFileSummary.ClientFileSummaries.First();
                var clientFileId = firstSummary.ClientFileId;
                var analysisId = firstSummary.RootSimId;

                _logger.LogInformation(
                    "✅ Using test client - ClientFileId: {ClientFileId}",
                    clientFileId
                );

                // 2. Fetch Client Details
                var clientFile = _figloServiceProvider.BusinessClient.FetchClientFile(
                    clientFileId,
                    new Figlo_Connections_Manager.Business.FetchClientFileSettings()
                );

                _logger.LogInformation(
                    "📋 FetchClientFile returned: {ClientFileIsNull}",
                    clientFile == null
                );

                if (clientFile == null)
                {
                    _logger.LogWarning("❌ Client file not found: {ClientFileId}", clientFileId);
                    return Result.Fail<Figlo.Shared.Models.ClientFinancialData>(
                        "Client file not found"
                    );
                }

                // 2.5 Get Client File Summary
                dynamic? clientSummary = null;
                try
                {
                    clientSummary = _figloServiceProvider.BusinessClient.GetClientFileSummary(
                        clientFileId
                    );
                    _logger.LogInformation("✅ Retrieved client file summary", (object)null);
                }
                catch (Exception summaryEx)
                {
                    _logger.LogWarning(
                        "⚠️ Could not fetch client file summary: {Message}",
                        summaryEx.Message
                    );
                }

                // 2.6 Fetch Advice (may contain personal details)
                dynamic? advice = null;
                try
                {
                    var fetchAdviceSettings =
                        new Figlo_Connections_Manager.Business.FetchAdviceSettings();
                    advice = _figloServiceProvider.BusinessClient.FetchAdvice(
                        clientFileId,
                        0, // adviceId
                        fetchAdviceSettings
                    );
                    _logger.LogInformation(
                        "✅ Fetched advice with personal information",
                        (object)null
                    );
                }
                catch (Exception adviceEx)
                {
                    _logger.LogWarning("⚠️ Could not fetch advice: {Message}", adviceEx.Message);
                }

                // 2.7 Get Client File Users
                dynamic? clientFileUsers = null;
                try
                {
                    clientFileUsers = _figloServiceProvider.BusinessClient.GetClientFileUsers(
                        clientFileId
                    );
                    _logger.LogInformation("✅ Retrieved client file users", (object)null);
                }
                catch (Exception usersEx)
                {
                    _logger.LogWarning(
                        "⚠️ Could not fetch client file users: {Message}",
                        usersEx.Message
                    );
                }

                // Log all properties of clientFile to see the actual structure
                _logger.LogInformation("🔍 ClientFile object structure:");
                if (clientFile != null)
                {
                    try
                    {
                        var type = clientFile.GetType();
                        var properties = type.GetProperties();
                        foreach (var prop in properties)
                        {
                            try
                            {
                                var value = prop.GetValue(clientFile);
                                _logger.LogInformation(
                                    "   Property: {PropertyName} = {PropertyValue}",
                                    prop.Name,
                                    value ?? "<null>"
                                );
                            }
                            catch (Exception ex)
                            {
                                _logger.LogInformation(
                                    "   Property: {PropertyName} = <error: {Error}>",
                                    prop.Name,
                                    ex.Message
                                );
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(
                            "⚠️ Could not inspect clientFile structure: {Message}",
                            ex.Message
                        );
                    }
                }

                // 3. Fetch Multiple Years Overview
                var multiYearParams =
                    new Figlo_Connections_Manager.Business.GetMultipleYearsOverviewsParams()
                    {
                        ClientFileId = clientFileId,
                        AdviceId = 0,
                        AnalysisId = analysisId,
                        ScenarioId = Guid.Empty,
                        CultureName = "en-US",
                    };

                var multiYearOverviews =
                    _figloServiceProvider.BusinessClient.GetMultipleYearsOverviews(multiYearParams);

                _logger.LogInformation(
                    "✅ Fetched {YearCount} years of overview data",
                    (object)(multiYearOverviews?.Overviews?.Count ?? 0)
                );

                // 4. Fetch Cards (Loans/Mortgages/Insurance)
                dynamic? cardsResult = null;
                try
                {
                    var cardsParams = new Figlo_Connections_Manager.Business.GetCardsSettings()
                    {
                        AdviceId = 0,
                        AnalysisId = analysisId,
                        ScenarioId = Guid.Empty,
                        CardDefinitionNames = new Figlo_Connections_Manager.Business.ArrayOfString
                        {
                            "Mortgage",
                        },
                    };

                    cardsResult = _figloServiceProvider.BusinessClient.GetCards(cardsParams);

                    _logger.LogInformation(
                        "✅ Fetched {CardCount} cards (products)",
                        (object)(cardsResult?.Cards?.Count ?? 0)
                    );
                }
                catch (Exception cardsEx)
                {
                    _logger.LogWarning("⚠️ Could not fetch cards: {Message}", cardsEx.Message);
                }

                // 5. Fetch Budget Overview
                dynamic? budgetOverview = null;
                try
                {
                    var budgetParams =
                        new Figlo_Connections_Manager.Business.GetBudgetOverviewParams()
                        {
                            ClientFileId = clientFileId,
                            AdviceId = 0,
                            AnalysisId = analysisId,
                            ScenarioId = Guid.Empty,
                            CultureName = "en-US",
                        };

                    budgetOverview = _figloServiceProvider.BusinessClient.GetBudgetOverview(
                        budgetParams
                    );

                    _logger.LogInformation("✅ Fetched budget overview data");
                }
                catch (Exception budgetEx)
                {
                    _logger.LogWarning(
                        "⚠️ Could not fetch budget overview: {Message}",
                        budgetEx.Message
                    );
                }

                // 6. Log raw API responses as JSON to file for debugging
                var jsonResponses = System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        ClientSummary = clientSummary,
                        Advice = advice,
                        ClientFileUsers = clientFileUsers,
                        ClientFile = clientFile,
                        MultiYearOverviews = multiYearOverviews,
                        CardsResult = cardsResult,
                        BudgetOverview = budgetOverview,
                    },
                    new System.Text.Json.JsonSerializerOptions
                    {
                        WriteIndented = true,
                        DefaultIgnoreCondition = System
                            .Text
                            .Json
                            .Serialization
                            .JsonIgnoreCondition
                            .WhenWritingNull,
                    }
                );

                // Write to debug file
                try
                {
                    var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    _logger.LogInformation("📂 Base directory: {BaseDir}", baseDir);

                    var logsDir = Path.Combine(baseDir, "logs");
                    Directory.CreateDirectory(logsDir);

                    var debugFilePath = Path.Combine(
                        logsDir,
                        $"figlo_api_responses_{clientFileId}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.json"
                    );

                    await System.IO.File.WriteAllTextAsync(debugFilePath, jsonResponses);
                    _logger.LogInformation(
                        "✅ Figlo API responses logged to: {FilePath}",
                        debugFilePath
                    );
                }
                catch (Exception logEx)
                {
                    _logger.LogWarning("⚠️ Could not write debug file: {Message}", logEx.Message);
                }

                // 7. Map to ClientFinancialData
                var financialData = MapToClientFinancialData(
                    clientFileId,
                    clientSummary!,
                    advice!,
                    clientFileUsers!,
                    clientFile,
                    multiYearOverviews!,
                    cardsResult!,
                    budgetOverview!
                );

                return Result.Ok(financialData);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Error fetching client financial data - {ExceptionMessage}",
                    ex.Message
                );
                return Result.Fail<ClientFinancialData>(ex.Message);
            }
        }

        private ClientFinancialData MapToClientFinancialData(
            Guid clientFileId,
            dynamic clientFileSummary,
            dynamic advice,
            dynamic clientFileUsers,
            dynamic clientFile,
            dynamic multiYearOverviews,
            dynamic cardsResult,
            dynamic budgetOverview
        )
        {
            var data = new Figlo.Shared.Models.ClientFinancialData
            {
                ClientId = clientFileId,
                Client = new Figlo.Shared.Models.ClientDetails(),
                Company = new Figlo.Shared.Models.CompanyDetails { Name = "Figlo", LogoUrl = "" },
            };

            // Extract client personal information from ClientSummary
            if (clientFileSummary != null)
            {
                try
                {
                    data.Client.FirstName = clientFileSummary.FirstName ?? "";
                    data.Client.SurName = clientFileSummary.SurName ?? "";
                    data.Client.Email = clientFileSummary.Email ?? "";
                    data.Client.PostalCode = clientFileSummary.PostalCode ?? "";
                    data.Client.City = clientFileSummary.City ?? "";
                    data.Client.Initials = clientFileSummary.Initials ?? "";

                    // Parse birth date
                    if (clientFileSummary.BirthDate != null)
                    {
                        if (
                            DateTime.TryParse(
                                clientFileSummary.BirthDate.ToString(),
                                out DateTime birthDate
                            )
                        )
                        {
                            data.Client.BirthDate = birthDate;
                            data.Client.DateOfBirth = birthDate;
                        }
                    }

                    // Map gender (1=Male, 2=Female, etc.)
                    try
                    {
                        if (clientFileSummary.Gender != null)
                        {
                            int genderCode = Convert.ToInt32(clientFileSummary.Gender);
                            data.Client.Gender = genderCode == 1 ? "Male" : "Female";
                            _logger.LogInformation(
                                "   Gender: {GenderCode} → {GenderString}",
                                genderCode,
                                data.Client.Gender
                            );
                        }
                    }
                    catch (Exception genderEx)
                    {
                        _logger.LogWarning(
                            "   ⚠️ Could not parse gender: {Message}",
                            genderEx.Message
                        );
                    }

                    // Map marital status
                    try
                    {
                        if (clientFileSummary.MaritalStatus != null)
                        {
                            var maritalStatusMap = new[]
                            {
                                "Unknown",
                                "Single",
                                "Married",
                                "Divorced",
                                "Widowed",
                            };
                            int maritalCode = Convert.ToInt32(clientFileSummary.MaritalStatus);
                            data.Client.MaritalStatus =
                                maritalCode >= 0 && maritalCode < maritalStatusMap.Length
                                    ? maritalStatusMap[maritalCode]
                                    : "Unknown";
                            _logger.LogInformation(
                                "   MaritalStatus: {MaritalCode} → {MaritalString}",
                                maritalCode,
                                data.Client.MaritalStatus
                            );
                        }
                    }
                    catch (Exception maritalEx)
                    {
                        _logger.LogWarning(
                            "   ⚠️ Could not parse marital status: {Message}",
                            maritalEx.Message
                        );
                    }

                    _logger.LogInformation(
                        "✅ Mapped client personal information from ClientSummary"
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        "⚠️ Error mapping ClientSummary properties: {Message}",
                        ex.Message
                    );
                }
            }

            // === TASK 1: Extract Financial Totals from MultiYearOverviews ===
            if (multiYearOverviews != null)
            {
                try
                {
                    _logger.LogInformation(
                        "📊 Task 1: Extracting financial totals from MultiYearOverviews..."
                    );

                    if (
                        multiYearOverviews.Overviews != null
                        && multiYearOverviews.Overviews.Count > 0
                    )
                    {
                        dynamic overviewItems = multiYearOverviews.Overviews[0].Items;

                        if (overviewItems != null && overviewItems.Count > 0)
                        {
                            // Convert to enumerable list for LINQ operations
                            List<dynamic> items = ((IEnumerable)overviewItems)
                                .Cast<dynamic>()
                                .ToList();

                            // Find "Total Income" line item
                            try
                            {
                                var totalIncomeItem = items.FirstOrDefault(x =>
                                    x.Description != null
                                    && x.Description.ToString() == "Total Income"
                                    && x.Values != null
                                    && ((IEnumerable)x.Values).Cast<dynamic>().Count() > 0
                                );

                                if (totalIncomeItem != null)
                                {
                                    var values = ((IEnumerable)totalIncomeItem.Values)
                                        .Cast<dynamic>()
                                        .ToList();
                                    var firstIncomeValue = values.FirstOrDefault();
                                    if (firstIncomeValue != null && firstIncomeValue.Value != null)
                                    {
                                        data.TotalWorkIncome = Convert.ToDecimal(
                                            firstIncomeValue.Value
                                        );
                                        _logger.LogInformation(
                                            "   Total Income: {Income}",
                                            data.TotalWorkIncome
                                        );
                                    }
                                }
                            }
                            catch (Exception incEx)
                            {
                                _logger.LogWarning(
                                    "   ⚠️ Could not extract Total Income: {Message}",
                                    incEx.Message
                                );
                            }

                            // Find "Total Expense" line item
                            try
                            {
                                var totalExpenseItem = items.FirstOrDefault(x =>
                                    x.Description != null
                                    && x.Description.ToString() == "Total Expense"
                                    && x.Values != null
                                    && ((IEnumerable)x.Values).Cast<dynamic>().Count() > 0
                                );

                                if (totalExpenseItem != null)
                                {
                                    var values = ((IEnumerable)totalExpenseItem.Values)
                                        .Cast<dynamic>()
                                        .ToList();
                                    var firstExpenseValue = values.FirstOrDefault();
                                    if (
                                        firstExpenseValue != null
                                        && firstExpenseValue.Value != null
                                    )
                                    {
                                        data.TotalExpenses = Convert.ToDecimal(
                                            firstExpenseValue.Value
                                        );
                                        _logger.LogInformation(
                                            "   Total Expenses: {Expenses}",
                                            data.TotalExpenses
                                        );
                                    }
                                }
                            }
                            catch (Exception expEx)
                            {
                                _logger.LogWarning(
                                    "   ⚠️ Could not extract Total Expense: {Message}",
                                    expEx.Message
                                );
                            }

                            // Find Bank account totals
                            try
                            {
                                var totalBankAccountItem = items.FirstOrDefault(x =>
                                    x.Description != null
                                    && x.Description.ToString() == "Total Bank account"
                                    && x.Values != null
                                    && ((IEnumerable)x.Values).Cast<dynamic>().Count() > 0
                                );

                                if (totalBankAccountItem != null)
                                {
                                    var values = ((IEnumerable)totalBankAccountItem.Values)
                                        .Cast<dynamic>()
                                        .ToList();
                                    var firstBankValue = values.FirstOrDefault();
                                    if (firstBankValue != null && firstBankValue.Value != null)
                                    {
                                        data.TotalAssets = Convert.ToDecimal(firstBankValue.Value);
                                        _logger.LogInformation(
                                            "   Total Bank Accounts: {Assets}",
                                            data.TotalAssets
                                        );
                                    }
                                }
                            }
                            catch (Exception bankEx)
                            {
                                _logger.LogWarning(
                                    "   ⚠️ Could not extract Total Bank account: {Message}",
                                    bankEx.Message
                                );
                            }

                            _logger.LogInformation(
                                "   ✅ Financial totals extracted from MultiYearOverviews"
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        "⚠️ Task 1 Error: Could not extract financial totals: {Message}",
                        ex.Message
                    );
                }
            }

            // === TASK 2: Build YearlyOverview Collection from MultiYearOverviews ===
            if (multiYearOverviews != null)
            {
                try
                {
                    _logger.LogInformation(
                        "📊 Task 2: Building YearlyOverview collection from MultiYearOverviews..."
                    );

                    if (
                        multiYearOverviews.Overviews != null
                        && multiYearOverviews.Overviews.Count > 0
                    )
                    {
                        data.YearlyOverviews = new List<Figlo.Shared.Models.YearlyOverview>();
                        dynamic overviewItems = multiYearOverviews.Overviews[0].Items;

                        if (overviewItems != null && overviewItems.Count > 0)
                        {
                            try
                            {
                                // Convert to enumerable list for LINQ operations
                                List<dynamic> items = ((IEnumerable)overviewItems)
                                    .Cast<dynamic>()
                                    .ToList();

                                // Find "Total Income" line item
                                var incomeItem = items.FirstOrDefault(x =>
                                    x.Description != null
                                    && x.Description.ToString() == "Total Income"
                                    && x.Values != null
                                    && ((IEnumerable)x.Values).Cast<dynamic>().Count() > 0
                                );

                                // Find "Total Expense" line item
                                var expenseItem = items.FirstOrDefault(x =>
                                    x.Description != null
                                    && x.Description.ToString() == "Total Expense"
                                    && x.Values != null
                                    && ((IEnumerable)x.Values).Cast<dynamic>().Count() > 0
                                );

                                if (incomeItem != null && expenseItem != null)
                                {
                                    // Get income values as enumerable
                                    var incomeValues = ((IEnumerable)incomeItem.Values)
                                        .Cast<dynamic>()
                                        .ToList();
                                    var expenseValues = ((IEnumerable)expenseItem.Values)
                                        .Cast<dynamic>()
                                        .ToList();

                                    // Iterate through income values and match with expenses
                                    foreach (var incomeValue in incomeValues)
                                    {
                                        try
                                        {
                                            int year = Convert.ToInt32(incomeValue.Year);
                                            decimal income = Convert.ToDecimal(
                                                incomeValue.Value ?? 0
                                            );

                                            // Find matching expense for this year
                                            decimal expense = 0;
                                            try
                                            {
                                                var matchingExpense = expenseValues.FirstOrDefault(
                                                    x => Convert.ToInt32(x.Year) == year
                                                );

                                                if (
                                                    matchingExpense != null
                                                    && matchingExpense.Value != null
                                                )
                                                {
                                                    expense = Convert.ToDecimal(
                                                        matchingExpense.Value
                                                    );
                                                }
                                            }
                                            catch (Exception expMatchEx)
                                            {
                                                _logger.LogWarning(
                                                    "   ⚠️ Could not find expense for year {Year}: {Message}",
                                                    year,
                                                    expMatchEx.Message
                                                );
                                            }

                                            // Create YearlyOverview object
                                            var yearlyOverview =
                                                new Figlo.Shared.Models.YearlyOverview
                                                {
                                                    Year = year,
                                                    Income = income,
                                                    Expenses = expense,
                                                    NetWorth = income - expense,
                                                };

                                            data.YearlyOverviews.Add(yearlyOverview);
                                        }
                                        catch (Exception yearEx)
                                        {
                                            _logger.LogWarning(
                                                "   ⚠️ Could not process year data: {Message}",
                                                yearEx.Message
                                            );
                                        }
                                    }

                                    if (data.YearlyOverviews.Count > 0)
                                    {
                                        _logger.LogInformation(
                                            "   ✅ Populated {Count} yearly overviews (years 2026-{LastYear})",
                                            data.YearlyOverviews.Count,
                                            data.YearlyOverviews.Last().Year
                                        );
                                    }
                                }
                                else
                                {
                                    _logger.LogWarning(
                                        "   ⚠️ Could not find 'Total Income' or 'Total Expense' line items"
                                    );
                                }
                            }
                            catch (Exception collectionEx)
                            {
                                _logger.LogWarning(
                                    "   ⚠️ Task 2 Error building collection: {Message}",
                                    collectionEx.Message
                                );
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        "⚠️ Task 2 Error: Could not build yearly overviews collection: {Message}",
                        ex.Message
                    );
                }
            }

            // Log all attributes from ClientSummary
            _logger.LogInformation("📦 === ClientSummary Properties ===");
            LogObjectProperties(clientFileSummary);

            // Log all attributes from Advice
            _logger.LogInformation("📦 === Advice Properties ===");
            LogObjectProperties(advice);

            // Log all attributes from ClientFileUsers
            _logger.LogInformation("📦 === ClientFileUsers Properties ===");
            LogObjectProperties(clientFileUsers);

            // Log all attributes from ClientFile
            _logger.LogInformation("📦 === ClientFile Properties ===");
            LogObjectProperties(clientFile);

            // Log all attributes from MultiYearOverviews
            _logger.LogInformation("📦 === MultiYearOverviews Properties ===");
            LogObjectProperties(multiYearOverviews);

            // Log all attributes from CardsResult
            _logger.LogInformation("📦 === CardsResult Properties ===");
            LogObjectProperties(cardsResult);

            // Log all attributes from BudgetOverview
            _logger.LogInformation("📦 === BudgetOverview Properties ===");
            LogObjectProperties(budgetOverview);

            return data;
        }

        private void LogObjectProperties(dynamic obj)
        {
            if (obj == null)
            {
                _logger.LogInformation("   [Object is NULL]");
                return;
            }

            try
            {
                var type = obj.GetType();
                _logger.LogInformation("   Type: {TypeName}", (object)type.Name);

                var properties = type.GetProperties();
                if (properties.Length == 0)
                {
                    _logger.LogInformation("   [No properties found]");
                    return;
                }

                var sortedProps = new List<System.Reflection.PropertyInfo>(properties);
                sortedProps.Sort((a, b) => a.Name.CompareTo(b.Name));

                foreach (var prop in sortedProps)
                {
                    try
                    {
                        var value = prop.GetValue(obj);
                        var displayValue = value == null ? "<NULL>" : value.ToString();
                        if (displayValue.Length > 100)
                            displayValue = displayValue.Substring(0, 100) + "...";

                        _logger.LogInformation(
                            "   {PropertyName}: {PropertyValue}",
                            (object)prop.Name,
                            (object)displayValue
                        );
                    }
                    catch (Exception ex)
                    {
                        _logger.LogInformation(
                            "   {PropertyName}: <ERROR: {Error}>",
                            (object)prop.Name,
                            (object)ex.Message
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    "⚠️ Could not log object properties: {Message}",
                    (object)ex.Message
                );
            }
        }

        private object GetDynamicProperty(dynamic obj, string propertyName)
        {
            if (obj == null)
                return null;
            try
            {
                var prop = obj.GetType().GetProperty(propertyName);
                if (prop != null)
                    return prop.GetValue(obj);
            }
            catch { }
            return null;
        }

        private dynamic ExtractObjectStructure(
            object? obj,
            int depth = 0,
            HashSet<int>? visited = null
        )
        {
            if (obj == null)
                return null;

            visited ??= new HashSet<int>();
            int objHashCode = obj.GetHashCode();

            // Prevent circular references
            if (visited.Contains(objHashCode) || depth > 5)
                return null;

            visited.Add(objHashCode);

            var type = obj.GetType();

            // Handle primitive types
            if (type.IsPrimitive || type == typeof(string) || type == typeof(decimal))
                return $"<{type.Name}>";

            // Handle collections
            if (obj is System.Collections.IEnumerable enumerable && type != typeof(string))
            {
                var items = enumerable.Cast<object>().Take(1).ToList();
                if (items.Count > 0)
                {
                    return new object[]
                    {
                        new
                        {
                            __type = items[0].GetType().Name,
                            __structure = ExtractObjectStructure(items[0], depth + 1, visited),
                        },
                    };
                }
                return Array.Empty<object>();
            }

            // Handle objects - extract property names (try public first, then all)
            var properties = new Dictionary<string, dynamic> { { "__type", type.Name } };

            // Try public properties first
            var publicProps = type.GetProperties(
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.IgnoreCase
            );

            // If no public properties, try all properties (including private/protected)
            var allProps =
                publicProps.Length > 0
                    ? publicProps
                    : type.GetProperties(
                        System.Reflection.BindingFlags.Public
                            | System.Reflection.BindingFlags.NonPublic
                            | System.Reflection.BindingFlags.Instance
                    );

            if (allProps.Length == 0)
            {
                // No properties found, try fields
                var fields = type.GetFields(
                    System.Reflection.BindingFlags.Public
                        | System.Reflection.BindingFlags.NonPublic
                        | System.Reflection.BindingFlags.Instance
                );

                if (fields.Length == 0)
                {
                    properties["__info"] = "No properties or fields found";
                }
                else
                {
                    foreach (var field in fields)
                    {
                        try
                        {
                            var value = field.GetValue(obj);
                            properties[field.Name] = ExtractObjectStructure(
                                value,
                                depth + 1,
                                new HashSet<int>(visited)
                            );
                        }
                        catch
                        {
                            properties[field.Name] = "<error>";
                        }
                    }
                }
            }
            else
            {
                foreach (var prop in allProps)
                {
                    try
                    {
                        var value = prop.GetValue(obj);
                        properties[prop.Name] = ExtractObjectStructure(
                            value,
                            depth + 1,
                            new HashSet<int>(visited)
                        );
                    }
                    catch
                    {
                        properties[prop.Name] = "<error>";
                    }
                }
            }

            return properties;
        }
    }
}
