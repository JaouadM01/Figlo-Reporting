using System;
using Figlo.Shared.Models;

namespace Figlo.Shared.DTOs
{
    public class WidgetDto
    {
        public Guid? Id { get; set; }
        public string? WidgetType { get; set; }
        public PositionDto Position { get; set; } = new();
        public bool IsEditable { get; set; }
        public string? Content { get; set; }
        public string? AltText { get; set; }
        public Guid? PageId { get; set; }
        public string? PreviewHtml { get; set; }
        public string? CustomCss { get; set; }
        public string? ImageData { get; set; }
    }
}
