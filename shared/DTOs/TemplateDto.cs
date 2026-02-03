using System;
using System.Collections.Generic;

namespace Figlo.Shared.DTOs
{
    public class TemplateDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<SectionDto> Sections { get; set; } = new();
        public DateTime? CreatedAt { get; set; }
        public bool HasTableOfContents { get; set; }
        public string? CustomCss { get; set; }
    }
}
