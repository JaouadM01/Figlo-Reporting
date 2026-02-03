using System.ComponentModel.DataAnnotations;

namespace Figlo.Shared.Models;

public class Widget
{
    [Key]
    public Guid Id { get; set; }
    public string? WidgetType { get; set; }
    public Position Position { get; set; } = new();
    public bool IsEditable { get; set; }
    public string? Content { get; set; }
    public string? AltText { get; set; }
    public Guid PageId { get; set; }
    public Page? Page { get; set; }

    // preview HTML voor de editor
    public string? PreviewHtml { get; set; }
    // custom CSS voor de widget
    public string? CustomCss { get; set; }
    // image data voor image widgets (URL)
    public string? ImageData { get; set; }

    // Voor niet-interactieve widgets (zonder user input)
    public virtual Task<string> RenderAsync(object clientData)
    {
        // Default implementation voor basic widgets
        return Task.FromResult(Content ?? "");
    }

    // Voor interactieve widgets (met user input) 
    public virtual Task<string> RenderAsync(object clientData, Dictionary<Guid, string>? userInputs)
    {
        // Default: gebruik de niet-interactieve versie
        return RenderAsync(clientData);
    }
}

public class Position
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int ZIndex { get; set; }
}
