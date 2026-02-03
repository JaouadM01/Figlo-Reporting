using System.Text.Json;
using backend.Helpers;
using backend.services;
using Figlo.Shared.DTOs;
using Figlo.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Cosmos;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TemplatesController : ControllerBase
    {
        private readonly ITemplateService _templateService;

        public TemplatesController(ITemplateService templateService)
        {
            _templateService = templateService;
        }

        [HttpPost]
        public async Task<ActionResult<TemplateDto>> CreateTemplate(
            [FromBody] TemplateDto templateDto
        )
        {
            if (templateDto == null)
            {
                return BadRequest(new { error = "Template data is required" });
            }

            var result = await _templateService.CreateTemplateAsync(templateDto);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors);
            }
            return CreatedAtAction(nameof(GetTemplate), new { id = result.Value.Id }, result.Value);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<TemplateDto>> GetTemplate(Guid id)
        {
            var result = await _templateService.GetTemplateByIdAsync(id);
            if (result.IsFailed)
                return NotFound(result.Errors);
            return Ok(result.Value);
        }

        [HttpGet("by-name/{name}")]
        public async Task<ActionResult<TemplateDto>> GetTemplate(string name)
        {
            var result = await _templateService.GetTemplateByNameAsync(name);
            if (result.IsFailed)
                return NotFound(result.Errors);
            return Ok(result.Value);
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult<TemplateDto>> UpdateTemplate(
            Guid id,
            [FromBody] TemplateDto templateDto
        )
        {
            if (id != templateDto.Id)
            {
                return BadRequest(new { error = "Template ID mismatch." });
            }

            var result = await _templateService.UpdateTemplateAsync(templateDto);
            if (result.IsFailed)
                return BadRequest(result.Errors);
            return Ok(result.Value);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTemplate(Guid id)
        {
            var result = await _templateService.DeleteTemplateAsync(id);
            if (result.IsFailed)
                return NotFound(result.Errors);
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<List<TemplateDto>>> ListTemplates()
        {
            var templates = await _templateService.GetAllTemplatesAsync();
            return Ok(templates);
        }

        [HttpGet("export/{id}")]
        public async Task<IActionResult> ExportTemplate(Guid id)
        {
            var result = await _templateService.ExportTemplateToJsonAsync(id);
            if (result.IsFailed)
                return NotFound(result.Errors);
            var fileName = $"template-{id}.json";
            return File(
                System.Text.Encoding.UTF8.GetBytes(result.Value),
                "application/json",
                fileName
            );
        }

        // This endpoint is hidden from Swagger documentation and is intended to be testen through Postman or similar tools.
        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> ImportTemplate([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "No file uploaded." });
            }

            using var stream = new StreamReader(file.OpenReadStream());
            var json = await stream.ReadToEndAsync();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            try
            {
                var package = JsonSerializer.Deserialize<ExportPackageDto>(json, options);
                if (package?.Template != null)
                {
                    var result = await _templateService.ImportTemplateFromJsonAsync(
                        package.Template
                    );
                    if (result.IsFailed)
                        return BadRequest(result.Errors);
                    return Ok(result.Value);
                }
                else
                {
                    return BadRequest(
                        new
                        {
                            error = "Template object not found in file. Expected format: { \"template\": {...} }",
                        }
                    );
                }
            }
            catch (JsonException ex)
            {
                return BadRequest(new { error = "Invalid JSON format in file: " + ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "File import error: " + ex.Message });
            }
        }

        [HttpPost("import/json")]
        public async Task<IActionResult> ImportTemplateJson([FromBody] object jsonContent)
        {
            if (jsonContent == null)
            {
                return BadRequest(new { error = "JSON content is required." });
            }

            var rawJson = jsonContent.ToString();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            try
            {
                if (string.IsNullOrEmpty(rawJson))
                {
                    return BadRequest(new { error = "JSON content cannot be empty" });
                }

                var package = JsonSerializer.Deserialize<ExportPackageDto>(rawJson, options);
                if (package?.Template != null)
                {
                    var result = await _templateService.ImportTemplateFromJsonAsync(
                        package.Template
                    );
                    if (result.IsFailed)
                        return BadRequest(result.Errors);
                    return Ok(result.Value);
                }
                else
                {
                    return BadRequest(
                        new
                        {
                            error = "Template object not found in JSON. Expected format: { \"template\": {...} }",
                        }
                    );
                }
            }
            catch (JsonException ex)
            {
                return BadRequest(new { error = "Invalid JSON format: " + ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Import error: " + ex.Message });
            }
        }

        [HttpGet("widget-configuration")]
        public ActionResult<object> GetWidgetConfiguration()
        {
            var configuration = WidgetDiscovery.GetCompleteWidgetConfiguration();
            return Ok(configuration);
        }

        [HttpGet("preview-HTML")]
        public ActionResult<object> GetWidgetPreviewHtml(string widgetType)
        {
            var preview = WidgetDiscovery.GetWidgetPreviewHTML(widgetType);
            if (preview == null)
            {
                return NotFound(new { error = "Widget type not found." });
            }
            // Gebruik reflection of dynamic om previewHtml/content uit het object te halen
            var previewHtml = preview.GetType().GetProperty("previewHtml")?.GetValue(preview, null);
            var content = preview.GetType().GetProperty("content")?.GetValue(preview, null);
            var customCss = preview.GetType().GetProperty("customCss")?.GetValue(preview, null);
            return Ok(
                new
                {
                    widgetType,
                    previewHtml,
                    content,
                    customCss,
                }
            );
        }

        [HttpGet("Widget-Names")]
        public ActionResult<List<string>> GetWidgetNames()
        {
            var widgetNames = WidgetDiscovery.GetWidgetNames();
            return Ok(widgetNames);
        }

        [HttpGet("health/cosmos-check")]
        public async Task<IActionResult> CheckCosmosDb(
            [FromServices] CosmosClient? cosmosClient = null
        )
        {
            if (cosmosClient == null)
            {
                return BadRequest(
                    new
                    {
                        status = "error",
                        message = "Cosmos DB is not configured. Run in Production mode to use Cosmos DB.",
                    }
                );
            }

            try
            {
                // Test de verbinding
                var database = cosmosClient.GetDatabase("figlo-new-reporting");
                var container = database.GetContainer("Templates");

                // Probeer een test document in te voegen
                dynamic testItem = new { id = "test-" + Guid.NewGuid(), message = "Test from API" };
                var response = await container.CreateItemAsync(testItem);

                return Ok(
                    new
                    {
                        status = "success",
                        message = "Cosmos DB connection works!",
                        itemId = response.Resource.id,
                    }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = "error", message = ex.Message });
            }
        }
    }
}
