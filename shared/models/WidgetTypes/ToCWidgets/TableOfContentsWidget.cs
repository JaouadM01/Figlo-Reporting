using System.Text.Json;
using Figlo.Shared.DTOs;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class TableOfContentsWidget : TocWidget
    {
        public TableOfContentsWidget()
        {
            Position = new Position();
            AltText = "Table of Contents navigation";
            IsEditable = false;
            CustomCss =
                @"
                .table-of-contents {
                    font-family: 'Segoe UI', sans-serif;
                    margin: 8px 0;
                    padding: 16px;
                    background: rgba(245, 249, 255, 0.5);
                    border-radius: 4px;
                }
                .toc-title {
                    font-size: 16px;
                    font-weight: 600;
                    color: #1976D2;
                    margin-bottom: 12px;
                }
                .toc-sections {
                    list-style: none;
                    padding: 0;
                    margin: 0;
                }
                .toc-section {
                    margin: 8px 0;
                }
                .section-title {
                    font-size: 14px;
                    font-weight: 600;
                    color: #333;
                    display: block;
                    margin: 6px 0;
                }
                .toc-pages {
                    list-style: none;
                    padding-left: 16px;
                    margin: 6px 0;
                }
                .toc-page {
                    display: flex;
                    justify-content: space-between;
                    align-items: center;
                    margin: 4px 0;
                    padding: 4px 0;
                    font-size: 13px;
                }
                .page-title {
                    color: #555;
                }
                .page-number {
                    color: #999;
                    font-size: 12px;
                }";
            // Generate PreviewHtml with mock data
            var mockTemplate = new TemplateDto
            {
                Sections = new List<SectionDto>
                {
                    new SectionDto
                    {
                        Title = "Inleiding",
                        PageNumber = 1,
                        Pages = new List<PageDto>
                        {
                            new PageDto { Title = "Welkom", PageNumber = 1 },
                            new PageDto { Title = "Overzicht", PageNumber = 2 },
                        },
                    },
                    new SectionDto
                    {
                        Title = "Financiële Analyse",
                        PageNumber = 2,
                        Pages = new List<PageDto>
                        {
                            new PageDto { Title = "Inkomsten", PageNumber = 3 },
                            new PageDto { Title = "Uitgaven", PageNumber = 4 },
                        },
                    },
                },
            };
            var mockRenderData = new { Template = mockTemplate };
            PreviewHtml = RenderAsync(mockRenderData).Result;
        }

        /// <summary>
        /// Renders a Table of Contents widget based on template data.
        ///
        /// Expected input format from BFF service:
        /// { Template = TemplateDto}
        ///
        /// The TemplateDto contains:
        /// - Sections: List<SectionDto> with section titles (hoofdstukken)
        ///   - Pages: List<PageDto> with page titles and numbers (onderkopjes)
        ///
        /// Output structure:
        /// - Hoofdstukken = Section titles
        /// - Onderkopjes = Page titles + page numbers
        /// </summary>
        public override Task<string> RenderAsync(object renderData)
        {
            try
            {
                if (renderData == null)
                {
                    return Task.FromResult(
                        "<div class='table-of-contents'><div class='toc-title'>Inhoudsopgave</div><p>No template data available</p></div>"
                    );
                }

                // Extract Template property which should be TemplateDto
                var renderType = renderData.GetType();
                var templateProperty = renderType.GetProperty("Template");

                if (templateProperty == null)
                {
                    return Task.FromResult(
                        $"<div class='widget-error'>Table of Contents Widget Error: No Template property found</div>"
                    );
                }

                var templateData = templateProperty.GetValue(renderData);
                if (templateData == null)
                {
                    return Task.FromResult(
                        $"<div class='widget-error'>Table of Contents Widget Error: Template data is null</div>"
                    );
                }

                // Template should be TemplateDto
                if (templateData is not TemplateDto template)
                {
                    return Task.FromResult(
                        $"<div class='widget-error'>Table of Contents Widget Error: Template must be TemplateDto, got {templateData.GetType().Name}</div>"
                    );
                }

                if (template.Sections == null || !template.Sections.Any())
                {
                    return Task.FromResult(
                        "<div class='table-of-contents'><div class='toc-title'>Inhoudsopgave</div><p>No sections available</p></div>"
                    );
                }
                var tocHtml = "<div class='table-of-contents'>";
                tocHtml += "<div class='toc-title'>Inhoudsopgave</div>";
                tocHtml += "<ul class='toc-sections'>";

                // Sorteer secties op PageNumber
                var sortedSections = template.Sections.OrderBy(s => s.PageNumber).ToList();
                foreach (var section in sortedSections)
                {
                    var sectionTitle = section.Title ?? "Untitled Section";

                    // Hoofdstuk = Sectie title
                    tocHtml += $"<li class='toc-section'>";
                    tocHtml += $"<span class='section-title'>{sectionTitle}</span>";

                    // Onderkopjes = Page titles + page numbers
                    if (section.Pages != null && section.Pages.Any())
                    {
                        tocHtml += "<ul class='toc-pages'>";
                        // Sorteer pagina's op PageNumber
                        var sortedPages = section.Pages.OrderBy(p => p.PageNumber).ToList();
                        foreach (var page in sortedPages)
                        {
                            var pageTitle = page.Title ?? "Untitled Page";
                            var pageNumber = page.PageNumber;
                            if (pageNumber > 0)
                            {
                                tocHtml += $"<li class='toc-page'>";
                                tocHtml += $"<span class='page-title'>{pageTitle}</span>";
                                tocHtml += $"<span class='page-number'>{pageNumber}</span>";
                                tocHtml += "</li>";
                            }
                        }
                        tocHtml += "</ul>";
                    }

                    tocHtml += "</li>";
                }

                tocHtml += "</ul>";
                tocHtml += "</div>";

                // Sla de gegenereerde HTML op in de Content property
                Content = tocHtml;

                return Task.FromResult(tocHtml);
            }
            catch (Exception ex)
            {
                var errorHtml =
                    $"<div class='error'>Error generating table of contents: {ex.Message}</div>";
                Content = errorHtml;

                return Task.FromResult(errorHtml);
            }
        }
    }
}
