using backend.database;
using Figlo.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.repositories
{
    public interface IReportTemplateRepository
    {
        Task<Template?> AddTemplateAsync(Template template);
        Task<Template?> GetTemplateByIdAsync(Guid id);
        Task<List<Template>> GetAllTemplatesAsync();
        Task<bool> DeleteTemplateAsync(Guid id);
        Task<Template?> UpdateTemplateAsync(Template template);
        Task<Template?> GetTemplateByNameAsync(string name);
    }

    public class ReportTemplateRepository : IReportTemplateRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ReportTemplateRepository> _logger;

        public ReportTemplateRepository(
            AppDbContext context,
            ILogger<ReportTemplateRepository> logger
        )
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Template?> AddTemplateAsync(Template template)
        {
            try
            {
                _context.Templates.Add(template);
                await _context.SaveChangesAsync();
                return template;
            }
            catch (Exception ex)
            {
                // Log the error so callers can see why saving failed during development
                _logger.LogError(ex, "Error saving template to database");
                return null;
            }
        }

        public async Task<Template?> GetTemplateByIdAsync(Guid id)
        {
            try
            {
                return await _context
                    .Templates.Include(t => t.Sections)
                    .ThenInclude(s => s.Pages)
                    .ThenInclude(p => p.Widgets)
                    .ThenInclude(p => p.Position)
                    .FirstOrDefaultAsync(t => t.Id == id);
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                _logger.LogError(ex, "Error fetching template by id: {TemplateId}", id);
                return null;
            }
        }

        public async Task<Template?> GetTemplateByNameAsync(string name)
        {
            try
            {
                return await _context
                    .Templates.Include(t => t.Sections)
                    .ThenInclude(s => s.Pages)
                    .ThenInclude(p => p.Widgets)
                    .ThenInclude(p => p.Position)
                    .FirstOrDefaultAsync(t => t.Name == name);
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                _logger.LogError(ex, "Error fetching template by name: {TemplateName}", name);
                return null;
            }
        }

        public async Task<List<Template>> GetAllTemplatesAsync()
        {
            try
            {
                return await _context
                    .Templates.Include(t => t.Sections)
                    .ThenInclude(s => s.Pages)
                    .ThenInclude(p => p.Widgets)
                    .ThenInclude(p => p.Position)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                _logger.LogError(ex, "Error fetching all templates");
                return new List<Template>();
            }
        }

        public async Task<bool> DeleteTemplateAsync(Guid id)
        {
            try
            {
                var template = await _context.Templates.FindAsync(id);
                if (template == null)
                    return false;
                _context.Templates.Remove(template);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                _logger.LogError(ex, "Error deleting template with id: {TemplateId}", id);
                return false;
            }
        }

        public async Task<Template> UpdateTemplateAsync(Template template)
        {
            try
            {
                await _context.SaveChangesAsync();
                return template;
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                _logger.LogError(ex, "Error updating template with id: {TemplateId}", template.Id);
                return null;
            }
        }

        internal AppDbContext GetContext()
        {
            return _context;
        }
    }
}
