using System.Collections;
using System.Text.Json;
using AutoMapper;
using backend.database;
using backend.Helpers;
using backend.repositories;
using Figlo.Shared.DTOs;
using Figlo.Shared.Models;
using FluentResults;

namespace backend.services
{
    public interface ITemplateService
    {
        Task<Result<TemplateDto>> CreateTemplateAsync(TemplateDto template);
        Task<Result<TemplateDto>> GetTemplateByIdAsync(Guid id);
        Task<Result<TemplateDto>> UpdateTemplateAsync(TemplateDto template);
        Task<Result<bool>> DeleteTemplateAsync(Guid id);
        Task<List<TemplateDto>> GetAllTemplatesAsync();
        Task<ValidationResult> ValidateCreationTemplateAsync(TemplateDto templateDto);
        Task<ValidationResult> ValidateTemplateAsync(TemplateDto templateDto);
        Task<Result<string>> ExportTemplateToJsonAsync(Guid templateId);
        Task<Result<TemplateDto>> ImportTemplateFromJsonAsync(TemplateDto jsonContent);
        Task<Result<TemplateDto>> GetTemplateByNameAsync(string name);
    }

    public class ReportTemplateService : ITemplateService
    {
        private readonly IReportTemplateRepository _reportTemplateRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ReportTemplateService> _logger;

        public ReportTemplateService(
            IReportTemplateRepository reportTemplateRepository,
            IMapper mapper,
            ILogger<ReportTemplateService> logger
        )
        {
            _reportTemplateRepository = reportTemplateRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<TemplateDto>> CreateTemplateAsync(TemplateDto template)
        {
            if (template == null)
                return Result.Fail<TemplateDto>("Template cannot be null.");
            var basicValidationResult = await ValidateCreationTemplateAsync(template);
            if (!basicValidationResult.IsValid)
            {
                _logger.LogWarning(
                    "Template failed basic validation. Errors: {Errors}. TemplateName: {TemplateName}",
                    template?.Name ?? "(no-name)",
                    string.Join(", ", basicValidationResult.Errors)
                );
                return Result.Fail<TemplateDto>(
                    "Template is not valid: " + string.Join(", ", basicValidationResult.Errors)
                );
            }

            var templateEntity = _mapper.Map<Template>(template);
            if (templateEntity == null)
            {
                _logger.LogError(
                    "Mapping TemplateDto to Template entity resulted in null. TemplateName: {TemplateName}",
                    template?.Name ?? "(no-name)"
                );
                return Result.Fail<TemplateDto>("Failed to map template data.");
            }
            templateEntity.Id = Guid.NewGuid();
            templateEntity.CreatedAt = DateTime.UtcNow;

            // Generate IDs for nested entities (Sections, Pages, Widgets)
            AssignNewGuids(templateEntity);

            var savedTemplate = await _reportTemplateRepository.AddTemplateAsync(templateEntity);
            if (savedTemplate == null)
            {
                _logger.LogError(
                    "Failed to save template to repository. TemplateName: {TemplateName}",
                    template?.Name ?? "(no-name)"
                );
                return Result.Fail<TemplateDto>("Failed to save template.");
            }

            var fullyValidatedTemplate = await ValidateCreationTemplateAsync(
                _mapper.Map<TemplateDto>(savedTemplate)
            );
            if (!fullyValidatedTemplate.IsValid)
            {
                _logger.LogWarning(
                    "Template failed full validation after creation. Errors: {Errors}. TemplateName: {TemplateName}",
                    string.Join(", ", fullyValidatedTemplate.Errors ?? new List<string>()),
                    template?.Name ?? "(no-name)"
                );
                await _reportTemplateRepository.DeleteTemplateAsync(savedTemplate.Id);
                return Result.Fail<TemplateDto>(
                    "Template is not valid after creation: "
                        + string.Join(", ", fullyValidatedTemplate.Errors ?? new List<string>())
                );
            }

            return Result.Ok(_mapper.Map<TemplateDto>(savedTemplate));
        }

        public async Task<Result<TemplateDto>> GetTemplateByIdAsync(Guid id)
        {
            var template = await _reportTemplateRepository.GetTemplateByIdAsync(id);
            if (template == null)
            {
                _logger.LogInformation("Template with ID {TemplateId} not found.", id);
                return Result.Fail<TemplateDto>("Template not found.");
            }

            template.Sections = template
                .Sections.OrderBy(s =>
                    s.Pages != null && s.Pages.Any() ? s.Pages.Min(p => p.PageNumber) : int.MaxValue
                )
                .ToList();
            foreach (var section in template.Sections)
            {
                if (section.Pages != null)
                {
                    section.Pages = section.Pages.OrderBy(p => p.PageNumber).ToList();
                }
            }

            return Result.Ok(_mapper.Map<TemplateDto>(template));
        }

        public async Task<Result<TemplateDto>> GetTemplateByNameAsync(string name)
        {
            var template = await _reportTemplateRepository.GetTemplateByNameAsync(name);
            if (template == null)
            {
                _logger.LogInformation("Template with name {TemplateName} not found.", name);
                return Result.Fail<TemplateDto>("Template not found.");
            }

            template.Sections = template
                .Sections.OrderBy(s =>
                    s.Pages != null && s.Pages.Any() ? s.Pages.Min(p => p.PageNumber) : int.MaxValue
                )
                .ToList();
            foreach (var section in template.Sections)
            {
                if (section.Pages != null)
                {
                    section.Pages = section.Pages.OrderBy(p => p.PageNumber).ToList();
                }
            }

            return Result.Ok(_mapper.Map<TemplateDto>(template));
        }

        public async Task<Result<TemplateDto>> UpdateTemplateAsync(TemplateDto templateDto)
        {
            if (templateDto == null)
            {
                _logger.LogWarning("UpdateTemplateAsync called with null TemplateDto.");
                return Result.Fail<TemplateDto>("Template cannot be null.");
            }

            var existingTemplate = await _reportTemplateRepository.GetTemplateByIdAsync(
                templateDto.Id ?? Guid.Empty
            );
            if (existingTemplate == null)
            {
                _logger.LogWarning(
                    "Template with ID {TemplateId} not found for update.",
                    templateDto.Id
                );
                return Result.Fail<TemplateDto>("Template not found.");
            }

            var deletedSuccess = await _reportTemplateRepository.DeleteTemplateAsync(
                existingTemplate.Id
            );
            if (!deletedSuccess)
            {
                _logger.LogInformation(
                    "Failed to delete existing template with ID {TemplateId} for update.",
                    existingTemplate.Id
                );
                return Result.Fail<TemplateDto>("Failed to delete existing template for update.");
            }

            var newData = _mapper.Map<Template>(templateDto);
            if (newData == null)
            {
                _logger.LogError(
                    "Mapping TemplateDto to Template entity resulted in null during update. TemplateId: {TemplateId}",
                    templateDto.Id
                );
                return Result.Fail<TemplateDto>("Failed to map template data for update.");
            }
            newData.Id = existingTemplate.Id; // behoud dezelfde ID
            newData.CreatedAt = existingTemplate.CreatedAt; // behoud originele aanmaakdatum
            AssignNewGuids(newData);

            var updatedTemplate = await _reportTemplateRepository.AddTemplateAsync(newData);
            if (updatedTemplate == null)
            {
                _logger.LogWarning(
                    "Failed to save updated template to repository. TemplateId: {TemplateId}",
                    templateDto.Id
                );
                return Result.Fail<TemplateDto>("Failed to save updated template.");
            }

            return Result.Ok(_mapper.Map<TemplateDto>(updatedTemplate));
        }

        private void AssignNewGuids(Template template)
        {
            // IMPORTANT: Only assign GUIDs to NEW entities (Guid.Empty).
            // Preserve existing GUIDs for updates to avoid data loss.
            // This assumes the frontend properly differentiates between:
            // - Existing entities: maintain their original IDs
            // - New entities: have Guid.Empty initially, get new IDs here

            foreach (var section in template.Sections)
            {
                // Only create new GUID if truly empty (new section)
                if (section.Id == Guid.Empty)
                {
                    section.Id = Guid.NewGuid();
                    _logger.LogDebug("Assigned new GUID to new section: {SectionId}", section.Id);
                }

                foreach (var page in section.Pages)
                {
                    if (page.Id == Guid.Empty)
                    {
                        page.Id = Guid.NewGuid();
                        _logger.LogDebug("Assigned new GUID to new page: {PageId}", page.Id);
                    }
                    // Set parent reference
                    page.SectionId = section.Id;

                    foreach (var widget in page.Widgets)
                    {
                        if (widget.Id == Guid.Empty)
                        {
                            widget.Id = Guid.NewGuid();
                            _logger.LogDebug(
                                "Assigned new GUID to new widget: {WidgetId}",
                                widget.Id
                            );
                        }
                        // Set parent reference
                        widget.PageId = page.Id;
                    }
                }

                // Set parent reference
                section.TemplateId = template.Id;
            }
        }

        public async Task<Result<bool>> DeleteTemplateAsync(Guid id)
        {
            var success = await _reportTemplateRepository.DeleteTemplateAsync(id);
            if (!success)
            {
                _logger.LogInformation("Failed to delete template with ID {TemplateId}.", id);
                return Result.Fail<bool>("Failed to delete template.");
            }
            return Result.Ok(success);
        }

        public async Task<List<TemplateDto>> GetAllTemplatesAsync()
        {
            var templates = await _reportTemplateRepository.GetAllTemplatesAsync();
            if (templates == null || templates.Count == 0)
                return new List<TemplateDto>();
            return _mapper.Map<List<TemplateDto>>(templates);
        }

        public async Task<ValidationResult> ValidateCreationTemplateAsync(TemplateDto templateDto)
        {
            if (templateDto == null)
                throw new ArgumentNullException(nameof(templateDto), "Given template is null.");

            var result = new ValidationResult();
            var errors = new List<string>();

            // 1. Controleer of er secties zijn (basis voor pagina's)
            if (templateDto.Sections == null || !templateDto.Sections.Any())
                errors.Add("Geen secties aanwezig (minimaal één sectie vereist).");

            // 2. Controleer of elke sectie minimaal één pagina heeft
            if (templateDto.Sections?.Any(s => s.Pages == null || !s.Pages.Any()) == true)
                errors.Add(
                    "Sommige secties missen pagina's (minimaal één pagina per sectie vereist)."
                );

            // 3. Stel het validatieresultaat in
            result.IsValid = !errors.Any();
            result.Errors = errors;
            return await Task.FromResult(result);
        }

        public async Task<ValidationResult> ValidateTemplateAsync(TemplateDto templateDto)
        {
            if (templateDto == null)
                throw new ArgumentNullException(nameof(templateDto), "Given template is null.");

            var result = new ValidationResult();
            var errors = new List<string>();

            // 1. Controleer TOC alleen als HasTableOfContents true is
            if (templateDto.HasTableOfContents)
            {
                // Voor nu simpel: als true, maar geen secties of ongeldige structuur, fout
                if (templateDto.Sections == null || !templateDto.Sections.Any())
                    errors.Add("TOC vereist, maar geen secties aanwezig.");
            }

            // 2. Controleer of er secties zijn (basis voor pagina's)
            if (templateDto.Sections == null || !templateDto.Sections.Any())
                errors.Add("Geen secties aanwezig (minimaal één sectie vereist).");

            // 3. Controleer alt-teksten voor WCAG (alle widgets moeten altText hebben, indien aanwezig)
            if (
                templateDto.Sections?.Any(s =>
                    s.Pages?.Any(p =>
                        p.Widgets?.Any(w => string.IsNullOrWhiteSpace(w.AltText)) ?? false
                    ) ?? false
                ) ?? false
            )
            {
                errors.Add("Sommige widgets missen altText (WCAG-eis).");
            }

            // 4. Schatting van pagina's gebaseerd op totaal aantal pagina's in alle secties (+1 voor TOC)
            int totalPages = templateDto.Sections?.Sum(s => s.Pages?.Count ?? 0) ?? 0;
            result.EstimatedPages = totalPages + (templateDto.HasTableOfContents ? 1 : 0);

            // 5. Stel het validatieresultaat in
            result.IsValid = !errors.Any();
            result.Errors = errors;
            return await Task.FromResult(result);
        }

        public async Task<Result<string>> ExportTemplateToJsonAsync(Guid templateId)
        {
            var template = await _reportTemplateRepository.GetTemplateByIdAsync(templateId);
            if (template == null)
            {
                _logger.LogInformation(
                    "Template with ID {TemplateId} not found for export.",
                    templateId
                );
                return Result.Fail<string>("Template not found.");
            }
            // Map naar DTO
            var templateDto = _mapper.Map<TemplateDto>(template);
            if (templateDto == null)
            {
                _logger.LogError(
                    "Mapping Template entity to TemplateDto resulted in null during export. TemplateId: {TemplateId}",
                    templateId
                );
                return Result.Fail<string>("Failed to map template data for export.");
            }
            // Clear all Ids to allow re-import as new template
            ClearAllIds(templateDto);

            // Wrap with export metadata so imports can be versioned/validated
            var package = new ExportPackageDto
            {
                Template = templateDto,
                ExportedAt = DateTime.UtcNow,
                Version = "1.0",
            };

            // Serializeer naar JSON-string (inclusief metadata)
            var json = JsonSerializer.Serialize(
                package,
                new JsonSerializerOptions { WriteIndented = true }
            );

            return Result.Ok(json);
        }

        public async Task<Result<TemplateDto>> ImportTemplateFromJsonAsync(TemplateDto jsonContent)
        {
            if (jsonContent == null)
            {
                _logger.LogWarning("ImportTemplateFromJsonAsync called with null JSON content.");
                return Result.Fail<TemplateDto>("Imported JSON content is null.");
            }

            // Map en valideer (AutoMapper retourneert null niet, dus deze check kan optioneel zijn)
            var templateDto = _mapper.Map<TemplateDto>(jsonContent);
            if (templateDto == null)
            {
                _logger.LogError(
                    "Mapping JSON content to TemplateDto resulted in null during import."
                );
                return Result.Fail<TemplateDto>("Invalid JSON format.");
            }

            // Valideer de geïmporteerde DTO
            var validationResult = await ValidateTemplateAsync(templateDto);
            if (!validationResult.IsValid)
            {
                return Result.Fail<TemplateDto>(
                    "Imported template is not valid: " + string.Join(", ", validationResult.Errors)
                );
            }

            // Sla op via de create-API
            return await CreateTemplateAsync(templateDto);
        }

        // used to clear all IDs in the template DTO and its nested entities, after which we can create a new template
        private void ClearAllIds(TemplateDto templateDto)
        {
            // Clear template ID
            templateDto.Id = Guid.Empty;

            // Clear IDs for all sections and their pages/widgets recursively
            if (templateDto.Sections != null)
            {
                foreach (var section in templateDto.Sections)
                {
                    section.Id = Guid.Empty;
                    section.TemplateId = Guid.Empty; // Also clear the foreign key reference

                    if (section.Pages != null)
                    {
                        foreach (var page in section.Pages)
                        {
                            page.Id = Guid.Empty;
                            page.SectionId = Guid.Empty; // Clear FK reference

                            if (page.Widgets != null)
                            {
                                foreach (var widget in page.Widgets)
                                {
                                    widget.Id = Guid.Empty;
                                    widget.PageId = Guid.Empty; // Clear FK reference
                                }
                            }
                        }
                    }
                }
            }
        }

        
    }
}
