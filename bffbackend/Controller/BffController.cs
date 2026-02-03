using Bffbackend.Models;
using Bffbackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bffbackend.Controller
{
    [ApiController]
    [Route("api/bff")]
    public class BffController : ControllerBase
    {
        private readonly IBffService _bffService;
        private readonly ILogger<BffController> _logger;

        public BffController(IBffService bffService, ILogger<BffController> logger)
        {
            _bffService = bffService;
            _logger = logger;
        }

        [HttpGet("report/{clientId}/{templateId}")]
        public async Task<IActionResult> GetFilledTemplate(Guid clientId, Guid templateId)
        {
            var result = await _bffService.GetFilledTemplateAsync(clientId, templateId);
            if (result.IsFailed)
                return NotFound(new { error = "Template not found" });
            var jsonResponse = _bffService.SendToFrontend(result.Value);
            return Ok(jsonResponse);
        }

        [HttpPost("report/previewPdf")]
        public async Task<IActionResult> PreviewFilledTemplate(
            [FromBody] PreviewSelectionRequestDto requestDto
        )
        {
            if (
                requestDto.ClientId == Guid.Empty
                || requestDto.TemplateId == Guid.Empty
                || requestDto.SelectedSectionIds == null
                || requestDto.SelectedPageIds == null
            )
            {
                return BadRequest(new { error = "Invalid input in the request." });
            }
            
            // Filter template based on selected sections and pages
            var filteredTemplate = await _bffService.FilterTemplateSectionsAndPagesAsync(
                requestDto.TemplateId,
                requestDto.SelectedSectionIds,
                requestDto.SelectedPageIds
            );
            if (filteredTemplate.IsFailed)
                return NotFound(filteredTemplate.Errors);

            // Convert string keys to Guid keys
            var userInputsGuid =
                requestDto.UserInputs?.ToDictionary(kv => Guid.Parse(kv.Key), kv => kv.Value)
                ?? new Dictionary<Guid, string>();

            // Generate filled preview template
            var filledTemplate = await _bffService.GetFilledPreviewTemplateAsync(
                filteredTemplate.Value,
                requestDto.ClientId,
                userInputsGuid
            );
            if (filledTemplate.IsFailed)
                return BadRequest(filledTemplate.Errors);

            // Genereer direct de PDF en return als file response
            var pdfResult = await _bffService.GetGeneratedPDF(filledTemplate.Value);
            if (pdfResult.IsFailed)
                return BadRequest(pdfResult.Errors);
            
            Response.Headers.Remove("Content-Disposition");
            Response.Headers["Content-Disposition"] = $"inline; filename=\"preview.pdf\"";
            return File(pdfResult.Value, "application/pdf");
        }

        [HttpPost("PDF-Preview")]
        public async Task<IActionResult> GetPDFPreviewUrl([FromBody] FilledTemplate filledTemplate)
        {
            var pdfResult = await _bffService.GetGeneratedPDF(filledTemplate);
            if (pdfResult.IsFailed)
            {
                return BadRequest(pdfResult.Errors);
            }
            Response.Headers.Remove("Content-Disposition");
            Response.Headers["Content-Disposition"] = $"inline; filename=\"preview.pdf\"";
            return File(pdfResult.Value, "application/pdf");
        }

        [HttpGet("clients")]
        public async Task<IActionResult> GetClients()
        {
            var result = await _bffService.FetchAllClientTestDataAsync();
            if (result.IsFailed)
                return NotFound(result.Errors);
            return Ok(result.Value);
        }

        [HttpGet("health/figlo-connection")]
        public async Task<IActionResult> TestFigloConnection()
        {
            var result = await _bffService.FigloBusinessConnectionTestAsync();
            if (result.IsFailed)
                return BadRequest(
                    new { status = "error", message = string.Join(", ", result.Errors) }
                );
            return Ok(new { status = "success", data = result.Value });
        }

        [HttpGet("health/figlo-methods")]
        public async Task<IActionResult> ListFigloMethods()
        {
            var result = await _bffService.ListFigloBusinessClientMethodsAsync();
            if (result.IsFailed)
                return BadRequest(
                    new { status = "error", message = string.Join(", ", result.Errors) }
                );
            return Ok(new { status = "success", data = result.Value });
        }

        [HttpGet("client-financial-data/test")]
        public async Task<IActionResult> GetClientFinancialDataTest()
        {
            var result = await _bffService.GetClientFinancialDataTestAsync();
            if (result.IsFailed)
                return BadRequest(
                    new { status = "error", message = string.Join(", ", result.Errors) }
                );
            return Ok(new { status = "success", data = result.Value });
        }
    }
}
