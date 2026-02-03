using System.Collections.Generic;
using System.Collections.Generic;
using Figlo.Shared.DTOs;
namespace Bffbackend.Models
{
    public class FilledTemplate
    {
    public Guid TemplateId { get; set; }
    public Guid ClientId { get; set; }
    public string? Name { get; set; }
    public string? CustomCss { get; set; }
    public List<SectionDto> Sections { get; set; } = new();
    public string? GeneratedHtml { get; set; }
    }

}