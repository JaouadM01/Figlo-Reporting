using System;
using System.Collections.Generic;

namespace Figlo.Shared.DTOs
{
    public class PageDto
    {
        public Guid? Id { get; set; }
        public int PageNumber { get; set; }
        public string? Title { get; set; }
        public List<WidgetDto> Widgets { get; set; } = new();
        public Guid? SectionId { get; set; }
        public string? CustomCss { get; set; }
    }
}