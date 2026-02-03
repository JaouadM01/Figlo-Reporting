namespace Figlo.Shared.Models
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new();
        public int EstimatedPages { get; set; }
    }
}
