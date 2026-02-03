using System;

namespace Figlo.Shared.DTOs
{
    public class ExportPackageDto
    {
        public TemplateDto Template { get; set; } = new TemplateDto();
        public DateTime ExportedAt { get; set; } = DateTime.UtcNow;
        public string Version { get; set; } = "1.0";
    }
}
