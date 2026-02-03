using System;
using System.Collections.Generic;
using Figlo.Shared.Models;

namespace Figlo.Shared.DTOs
{
    public class SectionDto
    {
        public Guid? Id { get; set; }
        public string? Title { get; set; }
        public List<PageDto> Pages { get; set; } = new();
        public int? PageNumber { get; set; }
        public Guid? TemplateId { get; set; }
        public string? CustomCss { get; set; }
    }
}
