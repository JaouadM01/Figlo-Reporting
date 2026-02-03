using System.ComponentModel.DataAnnotations;

namespace Figlo.Shared.Models;

public class Page
{
    [Key]
    public Guid Id { get; set; }
    public int PageNumber { get; set; }
    public string? Title { get; set; }
    public List<Widget> Widgets { get; set; } = new();
    public Guid SectionId { get; set; }
    public Section? Section { get; set; }
    public string? CustomCss { get; set; }
}
public class Section
{
    [Key]
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public List<Page> Pages { get; set; } = new();
    public int? PageNumber { get; set; }

    public Guid TemplateId { get; set; }
    public Template? Template { get; set; }
    public string? CustomCss { get; set; }
}
