using Figlo.Shared.Models;
using Figlo.Shared.Models.WidgetTypes;

namespace backend.Helpers
{
    // Reflection-based discovery of available Widget types and their categories.
    public static class WidgetDiscovery
    {
        public static object GetCompleteWidgetConfiguration()
        {
            var asm = typeof(Widget).Assembly;

            // Define known categories and the simple base type names to match in the inheritance chain.
            // We match by base type Name (no namespace) to be resilient to different namespaces.
            var categoryBaseNames = new Dictionary<string, string>
            {
                { "Text", "TextWidget" },
                { "Image", "ImageWidget" },
                { "Chart", "ChartWidget" },
                { "Reasoning", "ReasoningWidget" },
                { "TableOfContents", "TableOfContentsWidget" },
                { "Footer", "FooterWidget" },
                { "Header", "HeaderWidget" },
            };

            var subTypes = new Dictionary<string, Dictionary<string, string>>();

            // Initialize dictionaries for categories
            foreach (var cat in categoryBaseNames.Keys)
                subTypes[cat] = new Dictionary<string, string>();

            // Explicit overrides for known concrete widget type names -> category
            var explicitCategoryMap = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase
            )
            {
                // Text widgets
                { nameof(ClientDataWidget), "Text" },
                { nameof(GreetingWidget), "Text" },
                { nameof(PageTitleWidget), "Text" },
                { nameof(SectionTitleWidget), "Text" },
                // Image widgets
                { nameof(ImgWidget), "Image" },
                { nameof(LogoWidget), "Image" },
                // Chart widgets
                { nameof(BudgetOverviewWidget), "Chart" },
                { nameof(YearlyOverviewWidget), "Chart" },
                { nameof(YearlyNetWorths), "Chart" },
                { nameof(TableYearlyOverview), "Chart" },
                { nameof(ForcedPageBreak), "Chart" },
                { nameof(ChartPageBreakWidget), "Chart" },
                // Reasoning widgets

                // Table of contents
                { nameof(TableOfContentsWidget), "TableOfContents" },
                // Footer Widgets
                { nameof(FooterPageNumberWidget), "Footer" },
                // Header Widgets
                { nameof(HeaderCompanyLogoWidget), "Header" },
                // UserInput Widgets
                { nameof(RecommendationWidget), "UserInput" },
                { nameof(CustomTextWidget), "UserInput" },
            };

            // Find all non-abstract types assignable to Widget
            var widgetTypes = asm.GetTypes()
                .Where(t => !t.IsAbstract && typeof(Widget).IsAssignableFrom(t))
                .ToList();

            foreach (var t in widgetTypes)
            {
                // Skip the base Widget class itself
                if (t == typeof(Widget))
                    continue;

                // Determine which category this widget belongs to.
                var typeName = t.Name;

                // 1) explicit override by exact type name (highest priority)
                string? cat = null;
                if (explicitCategoryMap.TryGetValue(typeName, out var explicitCat))
                {
                    cat = explicitCat;
                }
                else
                {
                    // 2) inspect the inheritance chain to match by base type name
                    string? inspectCat = null;
                    var baseType = t.BaseType;
                    while (baseType != null && inspectCat == null)
                    {
                        // match by simple base type name
                        var match = categoryBaseNames.FirstOrDefault(kv =>
                            kv.Value == baseType.Name
                        );
                        if (!string.IsNullOrEmpty(match.Key))
                            inspectCat = match.Key;
                        baseType = baseType.BaseType;
                    }
                    cat = inspectCat;
                }
                if (string.IsNullOrEmpty(cat))
                    cat = "Other";
                if (!subTypes.ContainsKey(cat))
                    subTypes[cat] = new Dictionary<string, string>();

                // Use the CLR type name as identifier and a friendly name (split PascalCase)
                var friendly = SplitPascalCase(typeName);
                subTypes[cat][typeName] = friendly;
            }

            var widgetTypeList = subTypes.Keys.ToDictionary(k => k, k => k);

            return new { WidgetTypes = widgetTypeList, SubTypes = subTypes };
        }

        private static string SplitPascalCase(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
            var sb = new System.Text.StringBuilder();
            foreach (var c in input)
            {
                if (char.IsUpper(c) && sb.Length > 0)
                    sb.Append(' ');
                sb.Append(c);
            }
            return sb.ToString();
        }

        public static string[] GetWidgetNames()
        {
            return new[]
            {
                nameof(ClientDataWidget),
                nameof(CustomTextWidget),
                nameof(GreetingWidget),
                nameof(PageTitleWidget),
                nameof(SectionTitleWidget),
                nameof(ImgWidget),
                nameof(LogoWidget),
                nameof(BudgetOverviewWidget),
                nameof(YearlyOverviewWidget),
                nameof(RecommendationWidget),
                nameof(TableOfContentsWidget),
                nameof(TocWidget),
                nameof(FooterPageNumberWidget),
                nameof(HeaderCompanyLogoWidget),
                nameof(YearlyNetWorths),
                nameof(TableYearlyOverview),
                nameof(ForcedPageBreak),
                nameof(ChartPageBreakWidget),
            };
        }

        public static object GetWidgetPreviewHTML(string widgetType)
        {
            switch (widgetType)
            {
                case "ClientDataWidget":
                {
                    var clientDataWidget = new ClientDataWidget();
                    return new
                    {
                        previewHtml = clientDataWidget.PreviewHtml,
                        content = clientDataWidget.Content,
                        customCss = clientDataWidget.CustomCss,
                    };
                }
                case "CustomTextWidget":
                {
                    var w = new CustomTextWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "GreetingWidget":
                {
                    var w = new GreetingWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "PageTitleWidget":
                {
                    var w = new PageTitleWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "SectionTitleWidget":
                {
                    var w = new SectionTitleWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "ImgWidget":
                {
                    var w = new ImgWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "LogoWidget":
                {
                    var w = new LogoWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "BudgetOverviewWidget":
                {
                    var w = new BudgetOverviewWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "YearlyOverviewWidget":
                {
                    var w = new YearlyOverviewWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "TableYearlyOverview":
                {
                    var w = new TableYearlyOverview();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "ForcedPageBreak":
                {
                    var w = new ForcedPageBreak();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "ChartPageBreakWidget":
                {
                    var w = new ChartPageBreakWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "RecommendationWidget":
                {
                    var w = new RecommendationWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "TableOfContentsWidget":
                {
                    var w = new TableOfContentsWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "FooterPageNumberWidget":
                {
                    var w = new FooterPageNumberWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "HeaderCompanyLogoWidget":
                {
                    var w = new HeaderCompanyLogoWidget();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                case "YearlyNetWorths":
                {
                    var w = new YearlyNetWorths();
                    return new
                    {
                        previewHtml = w.PreviewHtml,
                        content = w.Content,
                        customCss = w.CustomCss,
                    };
                }
                default:
                    return new
                    {
                        widgetType = widgetType,
                        previewHtml = $"<div>Unknown Widget Type: {widgetType}</div>",
                        content = "",
                        customCss = "",
                    };
            }
        }
    }
}
