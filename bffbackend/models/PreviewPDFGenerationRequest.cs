namespace Bffbackend.Models
{
    public class PreviewSelectionRequestDto
    {
        public Guid ClientId { get; set; }
        public Guid TemplateId { get; set; }
        public List<Guid> SelectedSectionIds { get; set; }
        public List<Guid> SelectedPageIds { get; set; }
        public Dictionary<string, string>? UserInputs { get; set; }  // ← String keys, makkelijker!
    }
}
