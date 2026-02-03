using System.Text.Json;
using Figlo.Shared.DTOs;

namespace Figlo.Shared.Models.WidgetTypes
{
    public class FooterPageNumberWidget : FooterWidget
    {
        public FooterPageNumberWidget()
        {
            Position = new Position();
            AltText = $"Footer widget - Page Number Widget";
            IsEditable = false;
            Content = "<div class='footer-page-number'>Page {currentPage} of {totalPages}</div>";
            PreviewHtml = "<div class='footer-page-number'>Page 1 of 2</div>";
            CustomCss =
                @"
                .footer-page-number {
                    font-family: 'Segoe UI', sans-serif;
                    font-size: 12px;
                    color: #888;
                    text-align: center;
                    padding: 8px 0;
                    margin-top: 12px;
                }";
        }

        public override Task<string> RenderAsync(object renderData)
        {
            var content = Content ?? "";
            object templateObj = null;
            try
            {
                var prop = renderData?.GetType().GetProperty("Template");
                if (prop != null)
                {
                    templateObj = prop.GetValue(renderData);
                }
            }
            catch { }

            if (renderData == null)
            {
                return Task.FromResult(
                    "<div class='footer-page-number'>Page - of 1 <span class='widget-error'>Footer Page Widget Error: renderData is null</span></div>"
                );
            }
            if (templateObj == null)
            {
                return Task.FromResult(
                    "<div class='footer-page-number'>Page - of - <span class='widget-error'>Footer Page Widget Error: No Template property found in renderData</span></div>"
                );
            }

            dynamic template = templateObj;
            try
            {
                var allPages = new List<PageDto>();
                if (template?.Sections != null)
                {
                    foreach (var section in template.Sections)
                    {
                        if (section?.Pages != null)
                        {
                            foreach (var page in section.Pages)
                            {
                                if (page is PageDto dto)
                                    allPages.Add(dto);
                                else if (page != null)
                                    allPages.Add(
                                        JsonSerializer.Deserialize<PageDto>(
                                            JsonSerializer.Serialize(page)
                                        )
                                    );
                            }
                        }
                    }
                }

                int totalPages = allPages.Count > 0 ? allPages.Count : 1;
                var currentPage = allPages.FirstOrDefault(p => p?.Id == PageId);
                if (currentPage == null)
                {
                    var errorHtml =
                        $"<div class='footer-page-number'>Page - of {totalPages} <span class='widget-error'>Footer Page Widget Error: PageId {PageId} not found</span></div>";
                    Content = errorHtml;
                    return Task.FromResult(errorHtml);
                }

                int currentPageNumber = currentPage.PageNumber;
                var footerHtml =
                    $"<div class='footer-page-number'>Page {currentPageNumber} of {totalPages}</div>";
                Content = footerHtml;
                return Task.FromResult(footerHtml);
            }
            catch (Exception ex)
            {
                return Task.FromResult(
                    $"<div class='footer-page-number'><span class='widget-error'>Footer Page Widget Error: {ex.Message}</span></div>"
                );
            }
        }
    }
}
