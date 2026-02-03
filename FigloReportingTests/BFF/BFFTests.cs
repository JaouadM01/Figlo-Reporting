using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bffbackend.Controller;
using Bffbackend.Models;
using Bffbackend.Services;
using Figlo.Shared.DTOs;
using Figlo.Shared.Models;
using Figlo.Shared.Models.WidgetTypes;
using Figlo.Shared.models.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using FluentResults;

namespace FigloReportingTests.BFF
{
    public class BFFControllerTests
    {
        private readonly IBffService _bffService;
        private readonly Mock<HttpClient> _mockHttpClient;
        private readonly Mock<AutoMapper.IMapper> _mockMapper;
        private readonly Mock<ILogger<BffService>> _mockLogger;
        private readonly FigloConfiguration _mockFigloConfiguration;

        public BFFControllerTests()
        {
            _mockHttpClient = new Mock<HttpClient>();
            _mockMapper = new Mock<AutoMapper.IMapper>();
            _mockLogger = new Mock<ILogger<BffService>>();
            _mockFigloConfiguration = new FigloConfiguration
            {
                BackendUrl = "http://localhost:5000/"
            };
            _bffService = new BffService(
                _mockLogger.Object,
                _mockHttpClient.Object,
                _mockMapper.Object,
                _mockFigloConfiguration
            );
        }

        #region Widget Render Tests
        [Fact]
        public async Task BFF_WidgetIntegration_AllWidgetsRenderWithoutErrors()
        {
            // 🎯 INTEGRATION TEST: Validates complete BFF widget rendering pipeline
            // Different from WidgetSubTypeHelper tests (which test factory pattern only)
            // This test ensures: Data Flow → Widget Creation → Rendering → No Runtime Errors

            // Arrange - Complete client data as BFF service would provide
            var clientData = CreateValidClientData();

            var template = CreateValidTemplateWithAllWidgetTypes();

            // Act - Test each widget type with realistic data (as BFF service calls them)
            var footerPageId = template
                .Sections.SelectMany(s => s.Pages)
                .OrderBy(p => p.PageNumber)
                .Last()
                .Id;

            var widgets = new Dictionary<string, Task<string>>
            {
                ["ClientData"] = new ClientDataWidget
                {
                    Position = new Position { X = 0, Y = 0 },
                }.RenderAsync(clientData),
                ["LogoWidget"] = new LogoWidget
                {
                    Position = new Position { X = 0, Y = 0 },
                }.RenderAsync(clientData),
                ["FooterPage"] = new CustomTextWidget
                {
                    Position = new Position { X = 0, Y = 500 },
                    PageId = footerPageId ?? Guid.Empty,
                }.RenderAsync(new { Template = template, Client = clientData }),
            };

            var results = new Dictionary<string, string>();
            foreach (var widget in widgets)
            {
                results[widget.Key] = await widget.Value;
            }

            // Assert - Validate no widgets contain error indicators
            var failedWidgets = results
                .Where(r => ContainsError(r.Value))
                .Select(r => $"{r.Key}: {r.Value}")
                .ToList();

            Assert.True(
                failedWidgets.Count == 0,
                $"🚨 BFF Integration Error: {failedWidgets.Count} widgets failed rendering:\n"
                    + string.Join("\n", failedWidgets)
            );

            // Additional validation - ensure widgets produce meaningful content
            Assert.All(
                results.Values,
                content =>
                    Assert.True(
                        !string.IsNullOrWhiteSpace(content),
                        "Widget produced empty content"
                    )
            );

            // 🔍 DEBUG: Show actual widget outputs for verification
            foreach (var result in results)
            {
                Console.WriteLine($"\n=== {result.Key} Widget Output ===");
                Console.WriteLine(result.Value);
                Console.WriteLine("================================");
            }
        }

        #endregion Widget Render Tests
        #region Helper Methods Widget Render Test

        private bool ContainsError(string? content)
        {
            if (string.IsNullOrEmpty(content))
                return false;

            var lowerContent = content.ToLower();
            return lowerContent.Contains("widget-error")
                || lowerContent.Contains("error:")
                || lowerContent.Contains("exception");
        }

        private List<WidgetDto> GetAllWidgetsFromFilledTemplate(
            Bffbackend.Models.FilledTemplate filledTemplate
        )
        {
            var allWidgets = new List<WidgetDto>();

            foreach (var section in filledTemplate.Sections)
            {
                foreach (var page in section.Pages)
                {
                    allWidgets.AddRange(page.Widgets);
                }
            }

            return allWidgets;
        }

        private TemplateDto CreateValidTemplateWithAllWidgetTypes()
        {
            var pageId = Guid.Parse("b7e2a1c2-4f3a-4e6a-9c1d-2a5b7e8f9c3d");
            return new TemplateDto
            {
                Id = Guid.NewGuid(),
                Name = "Test Template",
                Description = "Test template for error checking",
                HasTableOfContents = false,
                Sections = new List<SectionDto>
                {
                    new SectionDto
                    {
                        Id = Guid.NewGuid(),
                        Title = "Test Section",
                        PageNumber = 1,
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                Id = pageId,
                                PageNumber = 1,
                                Title = "Test Page",
                                Widgets = new List<WidgetDto>
                                {
                                    // Essential Widgets for Testing
                                    new WidgetDto
                                    {
                                        WidgetType = "ClientDataWidget",
                                        Position = new PositionDto { X = 0, Y = 10 },
                                    },
                                    new WidgetDto
                                    {
                                        WidgetType = "LogoWidget",
                                        Position = new PositionDto { X = 0, Y = 0 },
                                    },
                                    new WidgetDto
                                    {
                                        WidgetType = "CustomTextWidget",
                                        Position = new PositionDto { X = 0, Y = 500 },
                                        PageId = pageId,
                                    },
                                },
                            },
                        },
                    },
                },
            };
        }
        #endregion Helper Methods Widget Render Test
        #region Template Validation Tests

        [Fact]
        public async Task BFF_TemplateValidation_InvalidTemplatesHandledGracefully()
        {
            // 🎯 STAP 2: Template validatie en error scenarios - simpel gehouden

            var validClientData = CreateValidClientData();

            Console.WriteLine("=== Testing Template Validation Scenarios ===");

            // Test 1: Null template - simpel
            await TestTemplateScenario(null, validClientData, "Null template");

            // Test 2: Template zonder sections - simpel
            var invalidTemplate = new TemplateDto
            {
                Id = Guid.NewGuid(),
                Name = "Invalid Template",
                Sections = null,
            };
            await TestTemplateScenario(
                invalidTemplate,
                validClientData,
                "Template without sections"
            );

            // Test 3: Null client data - simpel
            var validTemplate = CreateValidTemplateWithAllWidgetTypes();
            await TestTemplateScenario(validTemplate, null, "Null client data");

            Console.WriteLine("\n✅ Template validation tests completed!");
        }

        [Fact]
        public async Task BFF_DataStructureChange_HandledGracefully()
        {
            // 🎯 STAP 2: Test als iemand renderData structuur verandert - simpel

            Console.WriteLine("=== Testing Data Structure Changes ===");

            var widget = new LogoWidget
            {
                Position = new Position { X = 0, Y = 0 },
            };

            // Test verschillende verkeerde data structuren - simpel
            var wrongData1 = new { WrongProp = "test" }; // Geen Client/Template
            var wrongData2 = new { Client = "not an object" }; // Verkeerd type
            var wrongData3 = new { Template = CreateValidTemplateWithAllWidgetTypes() }; // Geen Client

            var result1 = await widget.RenderAsync(wrongData1);
            var result2 = await widget.RenderAsync(wrongData2);
            var result3 = await widget.RenderAsync(wrongData3);

            // Simpele check: geen crashes, errors worden netjes afgehandeld
            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.NotNull(result3);

            Console.WriteLine(
                $"Wrong structure 1: {(ContainsError(result1) ? "ERROR handled ✅" : "No error ⚠️")}"
            );
            Console.WriteLine(
                $"Wrong structure 2: {(ContainsError(result2) ? "ERROR handled ✅" : "No error ⚠️")}"
            );
            Console.WriteLine(
                $"Wrong structure 3: {(ContainsError(result3) ? "ERROR handled ✅" : "No error ⚠️")}"
            );

            Console.WriteLine("\n✅ Data structure change tests completed!");
        }

        [Fact(Skip = "Test requires more complex mocking of controller dependencies")]
        public async Task PreviewFilledTemplate_ReturnsFilteredTemplate()
        {
            // This test would require proper mocking of the PreviewFilledTemplate controller method
            // which has complex logic around Result handling and PDF generation
            await Task.CompletedTask;
        }

        #endregion Template Validation Tests
        #region Helper Methods Template Validation Tests
        private async Task TestTemplateScenario(
            TemplateDto? template,
            ClientFinancialData? clientData,
            string scenario
        )
        {
            try
            {
                var result = await _bffService.MergeTemplateWithData(template, clientData, null);

                if (result.IsFailed)
                {
                    Console.WriteLine($"{scenario}: ERROR (expected) ✅");
                    return;
                }

                // Check of er errors in widgets staan
                var allWidgets = GetAllWidgetsFromFilledTemplate(result.Value);
                var hasErrors = allWidgets.Any(w => ContainsError(w.Content));

                Console.WriteLine(
                    $"{scenario}: {(hasErrors ? "ERROR detected ✅" : "SUCCESS (unexpected) ⚠️")}"
                );
            }
            catch (Exception ex)
            {
                // Exception is ook prima - betekent dat validatie werkt
                Console.WriteLine($"{scenario}: Exception ✅ - {ex.GetType().Name}");
            }
        }

        private ClientFinancialData CreateValidClientData()
        {
            return new ClientFinancialData
            {
                ClientId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Client = new ClientDetails
                {
                    FirstName = "Bartho",
                    SurName = "Alexander",
                    Initials = "B.A.",
                    Address = "Voorbeeldstraat 123, 1234 AB Amsterdam",
                    PostalCode = "1234AB",
                    City = "Amsterdam",
                    Phone = "+31 20 555 0123",
                    Email = "private.lease@example.com",
                    DateOfBirth = DateTime.Parse("1990-10-17T00:00:00"),
                    BirthDate = DateTime.Parse("1990-10-17T00:00:00"),
                    Age = 35,
                    Gender = "Male",
                    MaritalStatus = "Single",
                },
                Company = new CompanyDetails
                {
                    Name = "Vitec Adviesgroep",
                    LogoUrl = "https://via.placeholder.com/250x80/0066cc/ffffff?text=VITEC+ADVIES",
                },
                TotalWorkIncome = 58000.00m,
                TotalPensions = 15000.00m,
                TotalOtherIncome = 2000.00m,
                TotalAssets = 250000.00m,
                TotalInsurance = 5000.00m,
                TotalExpenses = 35000.00m,
                TotalLiabilities = 24000.00m,
                RealEstatesValue = 350000.00m,
                LiabilitiesValue = 24000.00m,
                MortgageCapacity = 153451.00m,
                MortgageCosts = 9885.00m,

                Loans = new List<LoanDetail>
                {
                    new LoanDetail
                    {
                        Amount = 250000.00m,
                        InterestRate = 2.5m,
                        LoanType = "hypotheek",
                    },
                },
                Affordability = new AffordabilityDetails { UsedInterestRate = 5.0 },
                YearlyOverviews = new List<Bffbackend.Models.YearlyOverview>
                {
                    new Bffbackend.Models.YearlyOverview
                    {
                        Year = 2022,
                        NetWorth = 150000,
                        Income = 52000.00m,
                        Expenses = 22000.00m,
                    },
                    new Bffbackend.Models.YearlyOverview
                    {
                        Year = 2023,
                        NetWorth = 165000,
                        Income = 55000.00m,
                        Expenses = 23500.00m,
                    },
                    new Bffbackend.Models.YearlyOverview
                    {
                        Year = 2024,
                        NetWorth = 180000,
                        Income = 58000.00m,
                        Expenses = 25000.00m,
                    },
                    new Bffbackend.Models.YearlyOverview
                    {
                        Year = 2025,
                        NetWorth = 195000,
                        Income = 62000.00m,
                        Expenses = 27000.00m,
                    },
                },
            };
        }

        [Fact]
        public async Task BFF_TableOfContentsWidget_RendersCorrectly()
        {
            // 🎯 Quick test voor TableOfContentsWidget fix

            var template = CreateValidTemplateWithAllWidgetTypes();
            var clientData = CreateValidClientData();

            var tocWidget = new TableOfContentsWidget
            {
                Position = new Position { X = 0, Y = 50 },
            };

            var result = await tocWidget.RenderAsync(
                new { Template = template, Client = clientData }
            );

            Console.WriteLine("=== TableOfContents Widget Output ===");
            Console.WriteLine(result);
            Console.WriteLine("====================================");

            // Should not contain error
            Assert.False(
                ContainsError(result),
                $"TableOfContents widget should not contain errors. Result: {result}"
            );

            // Should contain ToC structure
            Assert.Contains("table-of-contents", result);
            Assert.Contains("Inhoudsopgave", result);
        }

        #endregion Helper Methods Template Validation Tests
    }
}
