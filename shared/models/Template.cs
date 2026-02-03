using System.Text.Json;
using System.ComponentModel.DataAnnotations;

namespace Figlo.Shared.Models;

public class Template
{
    [Key]
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public List<Section> Sections { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public bool HasTableOfContents { get; set; }
    public string? CustomCss { get; set; }
}
