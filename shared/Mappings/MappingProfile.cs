using System;
using System.Diagnostics;
using AutoMapper;
using Figlo.Shared.DTOs;
using Figlo.Shared.Models;

namespace Figlo.Shared.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Template, TemplateDto>().ReverseMap();
            CreateMap<Section, SectionDto>().ReverseMap();
            CreateMap<Page, PageDto>().ReverseMap();
            CreateMap<Position, PositionDto>().ReverseMap();

            // Widget mapping configuration
            // Entity -> DTO: use the WidgetType property value (important for Cosmos DB where CLR type is always Widget)
            CreateMap<Widget, WidgetDto>()
                .ForMember(
                    d => d.WidgetType,
                    opt => opt.MapFrom(s => s.WidgetType ?? s.GetType().Name)
                );

            // DTO -> Entity: construct correct concrete Widget based on WidgetType (string) if present,
            // otherwise fallback to existing numeric Type/SubType mapping via WidgetSubTypeHelper.
            CreateMap<WidgetDto, Widget>()
                .ConstructUsing(
                    (src, ctx) =>
                    {
                        // Use reflection to dynamically instantiate the correct Widget subclass based on WidgetType string.
                        // This eliminates the need for a hardcoded switch statement and automatically supports new widget types.
                        if (!string.IsNullOrEmpty(src.WidgetType))
                        {
                            try
                            {
                                // Build the full namespace path to the widget class
                                var fullTypeName =
                                    $"Figlo.Shared.Models.WidgetTypes.{src.WidgetType}";
                                Debug.WriteLine(
                                    $"[MappingProfile] Attempting to resolve widget type: {src.WidgetType}"
                                );
                                Debug.WriteLine($"[MappingProfile] Full type name: {fullTypeName}");

                                var widgetType = Type.GetType(fullTypeName);

                                // Verify the type exists and is a Widget subclass
                                if (
                                    widgetType != null
                                    && typeof(Widget).IsAssignableFrom(widgetType)
                                )
                                {
                                    Debug.WriteLine(
                                        $"[MappingProfile] ✓ Type found and valid: {widgetType.FullName}"
                                    );
                                    // Instantiate the widget using its parameterless constructor
                                    // (all Widget constructors initialize Position automatically)
                                    var instance = (Widget)Activator.CreateInstance(widgetType);
                                    Debug.WriteLine(
                                        $"[MappingProfile] ✓ Instance created: {instance.GetType().Name}"
                                    );
                                    return instance;
                                }
                                else
                                {
                                    Debug.WriteLine(
                                        $"[MappingProfile] ✗ Type not found or not a Widget subclass. Type.GetType() returned: {widgetType?.FullName ?? "null"}"
                                    );
                                }
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine(
                                    $"[MappingProfile] ✗ Exception during type resolution: {ex.GetType().Name} - {ex.Message}"
                                );
                                // If reflection fails (e.g., type not found), fall through to default
                            }
                        }
                        else
                        {
                            Debug.WriteLine(
                                $"[MappingProfile] No WidgetType provided (null or empty)"
                            );
                        }

                        // No WidgetType provided or type resolution failed: return a basic Widget instance with Position.
                        Debug.WriteLine($"[MappingProfile] ⚠ Falling back to base Widget type");
                        return new Widget { Position = new Position() };
                    }
                )
                // After constructing the correct concrete instance, map shared properties
                .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id ?? Guid.Empty))
                .ForMember(d => d.Position, opt => opt.MapFrom(s => s.Position))
                .ForMember(d => d.IsEditable, opt => opt.MapFrom(s => s.IsEditable))
                // Only map Content/AltText when the source explicitly provides a value.
                // This preserves constructor defaults on the concrete Widget implementations
                // when the DTO doesn't include Content/AltText (null).
                .ForMember(
                    d => d.Content,
                    opt =>
                    {
                        opt.Condition(src => src.Content != null);
                        opt.MapFrom(s => s.Content);
                    }
                )
                .ForMember(
                    d => d.AltText,
                    opt =>
                    {
                        opt.Condition(src => src.AltText != null);
                        opt.MapFrom(s => s.AltText);
                    }
                )
                // Map PreviewHtml and CustomCss when provided by the DTO so that
                // client-supplied preview HTML and per-widget CSS are persisted.
                .ForMember(
                    d => d.PreviewHtml,
                    opt =>
                    {
                        opt.Condition(src => src.PreviewHtml != null);
                        opt.MapFrom(s => s.PreviewHtml);
                    }
                )
                .ForMember(
                    d => d.CustomCss,
                    opt =>
                    {
                        opt.Condition(src => src.CustomCss != null);
                        opt.MapFrom(s => s.CustomCss);
                    }
                )
                .ForMember(
                    d => d.ImageData,
                    opt =>
                    {
                        opt.Condition(src => src.ImageData != null);
                        opt.MapFrom(s => s.ImageData);
                    }
                )
                .ForMember(d => d.PageId, opt => opt.MapFrom(s => s.PageId));
        }
    }
}
