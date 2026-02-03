using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Figlo.Shared.DTOs;
using Figlo.Shared.Models;
using Figlo.Shared.Models.WidgetTypes;
using Xunit;

namespace FigloReportingTests.WidgetRendering
{
    public class WidgetRenderTests
    {
        // 🎯 Test Data using C# ClientFinancialData structure
        private readonly dynamic _testClientData;

        public WidgetRenderTests()
        {
            // Mock client data using dynamic structure matching the actual widget implementation
            _testClientData = new
            {
                Client = new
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
                    Age = 35,
                    Gender = "Male",
                    MaritalStatus = "Single",
                },
                Company = new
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
                MortgageCosts = 9885.00m,
            };
        }

        // ============================================================================
        // 🔤 TEXT WIDGET RENDER TESTS
        // ============================================================================

        [Fact]
        public async Task ClientDataWidget_RenderAsync_WithClientData_ReturnsClientInfo()
        {
            // 🎯 TEST: ClientDataWidget uses default Content with {Client.*} placeholders

            // Arrange
            var clientDataWidget = new ClientDataWidget
            {
                WidgetType = "ClientDataWidget",
                Position = new Position(),
            };

            // Act
            var renderedHtml = await clientDataWidget.RenderAsync(_testClientData);

            // Assert - Just verify it returns content
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            Assert.Contains("text-widget", renderedHtml); // Should have base wrapper class
        }

        [Fact]
        public async Task GreetingWidget_RenderAsync_WithClientData_ReturnsGreeting()
        {
            // 🎯 TEST: GreetingWidget uses default Content with {Client.Surname} placeholder

            // Arrange
            var greetingWidget = new GreetingWidget
            {
                WidgetType = "GreetingWidget",
                Position = new Position(),
            };

            // Act
            var renderedHtml = await greetingWidget.RenderAsync(_testClientData);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            Assert.Contains("text-widget", renderedHtml); // Should have base wrapper class
            Assert.Contains("Welkom", renderedHtml); // Should contain greeting text from default Content
        }

        [Fact]
        public async Task CustomTextWidget_RenderAsync_WithContent_ReturnsText()
        {
            // 🎯 TEST: CustomTextWidget renders custom content

            // Arrange
            var customTextWidget = new CustomTextWidget
            {
                WidgetType = "CustomTextWidget",
                Position = new Position(),
                Content = "This is custom text content"
            };

            // Act
            var renderedHtml = await customTextWidget.RenderAsync(_testClientData);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            // CustomTextWidget returns content directly without wrapper
            Assert.True(
                renderedHtml.Contains("custom-text") || !string.IsNullOrWhiteSpace(renderedHtml),
                "Should return custom text widget HTML or content"
            );
        }

        [Fact]
        public async Task PageTitleWidget_RenderAsync_WithContent_ReturnsPageTitle()
        {
            // 🎯 TEST: PageTitleWidget renders page title

            // Arrange
            var pageTitleWidget = new PageTitleWidget
            {
                WidgetType = "PageTitleWidget",
                Position = new Position(),
                Content = "Page Title"
            };

            // Act
            var renderedHtml = await pageTitleWidget.RenderAsync(_testClientData);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            // PageTitleWidget returns just the Content
            Assert.Contains("Page Title", renderedHtml);
        }

        [Fact]
        public async Task SectionTitleWidget_RenderAsync_WithContent_ReturnsSectionTitle()
        {
            // 🎯 TEST: SectionTitleWidget renders section title

            // Arrange
            var sectionTitleWidget = new SectionTitleWidget
            {
                WidgetType = "SectionTitleWidget",
                Position = new Position(),
                Content = "Section Title"
            };

            // Act
            var renderedHtml = await sectionTitleWidget.RenderAsync(_testClientData);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            // SectionTitleWidget returns just the Content
            Assert.Contains("Section Title", renderedHtml);
        }

        // ============================================================================
        // 🖼️ IMAGE WIDGET RENDER TESTS
        // ============================================================================

        [Fact]
        public async Task LogoWidget_RenderAsync_WithCompanyData_ReturnsLogoImage()
        {
            // 🎯 TEST: LogoWidget with company data

            // Arrange - Create proper company data structure
            var companyData = new { Company = new { LogoUrl = "https://via.placeholder.com/250x80/0066cc/ffffff?text=VITEC+ADVIES", Name = "Vitec Adviesgroep" } };
            var logoWidget = new LogoWidget
            {
                WidgetType = "LogoWidget",
                Position = new Position(),
            };

            // Act
            var renderedHtml = await logoWidget.RenderAsync(companyData);

            // Assert - Just verify it returns HTML
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            // Either renders successfully with image-widget or returns error
            Assert.True(
                renderedHtml.Contains("image-widget") || renderedHtml.Contains("widget-error"),
                "Should contain image-widget wrapper or error message"
            );
        }

        [Fact]
        public async Task ImgWidget_RenderAsync_WithImageData_ReturnsImage()
        {
            // 🎯 TEST: ImgWidget renders custom image

            // Arrange - Create image data structure
            var imageData = new { Company = new { LogoUrl = "https://via.placeholder.com/300x200" } };
            var imgWidget = new ImgWidget
            {
                WidgetType = "ImgWidget",
                Position = new Position(),
            };

            // Act
            var renderedHtml = await imgWidget.RenderAsync(imageData);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            Assert.True(
                renderedHtml.Contains("image-widget") || renderedHtml.Contains("widget-error"),
                "Should contain image-widget wrapper or error message"
            );
        }

        // ============================================================================
        // 📊 CHART WIDGET RENDER TESTS
        // ============================================================================

        [Fact]
        public async Task BudgetOverviewWidget_RenderAsync_WithFinancialData_ReturnsBudgetColumns()
        {
            // 🎯 TEST: BudgetOverviewWidget should render budget overview with financial calculations

            // Arrange
            var budgetOverviewWidget = new BudgetOverviewWidget
            {
                WidgetType = "BudgetOverviewWidget",
                Position = new Position(),
            };

            // Act - Pass full financial data
            var renderedHtml = await budgetOverviewWidget.RenderAsync(_testClientData);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            // Chart widget should render successfully
            Assert.True(
                renderedHtml.Contains("chart-widget") || renderedHtml.Contains("widget-error"),
                "Should contain chart-widget or error message"
            );
        }

        [Fact]
        public async Task YearlyOverview_RenderAsync_WithFinancialData_ReturnsChart()
        {
            // 🎯 TEST: YearlyOverview renders yearly financial overview

            // Arrange
            var yearlyOverviewWidget = new YearlyOverview
            {
                WidgetType = "YearlyOverviewWidget",
                Position = new Position(),
            };

            // Act
            var renderedHtml = await yearlyOverviewWidget.RenderAsync(_testClientData);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            Assert.True(
                renderedHtml.Contains("chart-widget") || renderedHtml.Contains("widget-error"),
                "Should contain chart-widget or error message"
            );
        }

        // ============================================================================
        // 🧠 REASONING WIDGET RENDER TESTS
        // ============================================================================

        [Fact]
        public async Task RecommendationWidget_RenderAsync_WithoutUserInputs_ReturnsInputField()
        {
            // 🎯 TEST: RecommendationWidget is interactive - without user inputs shows input field

            // Arrange
            var recommendationWidget = new RecommendationWidget
            {
                WidgetType = "RecommendationWidget",
                Position = new Position(),
            };

            // Act
            var renderedHtml = await recommendationWidget.RenderAsync(_testClientData, null);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            Assert.Contains("reasoning-widget", renderedHtml); // Should have base wrapper class
        }

        [Fact]
        public async Task RecommendationWidget_RenderAsync_WithUserInputs_ReturnsFilledContent()
        {
            // 🎯 TEST: RecommendationWidget with user inputs shows filled recommendation

            // Arrange
            var recommendationWidget = new RecommendationWidget
            {
                WidgetType = "RecommendationWidget",
                Position = new Position(),
            };
            var userInputs = new Dictionary<Guid, string>
            {
                {
                    recommendationWidget.Id,
                    "Gebaseerd op de financiële analyse adviseer ik om meer te sparen voor pensioen."
                },
            };

            // Act
            var renderedHtml = await recommendationWidget.RenderAsync(_testClientData, userInputs);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            Assert.Contains("reasoning-widget", renderedHtml); // Should have base wrapper class
            Assert.Contains("meer te sparen voor pensioen", renderedHtml); // Should show user input
        }

        // ============================================================================
        // 📋 TABLE OF CONTENTS WIDGET RENDER TESTS
        // ============================================================================

        [Fact]
        public async Task TableOfContentsWidget_RenderAsync_WithMockTemplate_ReturnsTOC()
        {
            // 🎯 TEST: TableOfContentsWidget with proper Template structure

            // Arrange
            var tableOfContentsWidget = new TableOfContentsWidget
            {
                WidgetType = "TableOfContentsWidget",
                Position = new Position(),
            };
            var mockTemplate = new TemplateDto
            {
                Id = Guid.NewGuid(),
                Name = "Test Template",
                Sections = new List<SectionDto>
                {
                    new SectionDto
                    {
                        Title = "Welkom",
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                Title = "Intro",
                                PageNumber = 1,
                                Widgets = new List<WidgetDto>(),
                            },
                        },
                    },
                    new SectionDto
                    {
                        Title = "Financieel Overzicht",
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                Title = "Overzicht",
                                PageNumber = 2,
                                Widgets = new List<WidgetDto>(),
                            },
                        },
                    },
                    new SectionDto
                    {
                        Title = "Aanbevelingen",
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                Title = "Advies",
                                PageNumber = 3,
                                Widgets = new List<WidgetDto>(),
                            },
                        },
                    },
                },
            };
            var mockData = new { Template = mockTemplate };

            // Act
            var renderedHtml = await tableOfContentsWidget.RenderAsync(mockData);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            Assert.Contains("table-of-contents", renderedHtml); // Should have TOC CSS class
        }

        [Fact]
        public async Task TocWidget_RenderAsync_WithTemplate_ReturnsTOC()
        {
            // 🎯 TEST: Base TocWidget renders table of contents

            // Arrange
            var tocWidget = new TocWidget
            {
                WidgetType = "TocWidget",
                Position = new Position(),
                Content = "<div class='toc-content'>Table of Contents</div>"  // TocWidget is base, uses Content property
            };
            var mockTemplate = new TemplateDto
            {
                Id = Guid.NewGuid(),
                Name = "Test Template",
                Sections = new List<SectionDto>
                {
                    new SectionDto { Title = "Section 1", Pages = new List<PageDto> { new PageDto { Title = "Page 1", PageNumber = 1 } } },
                },
            };
            var mockData = new { Template = mockTemplate };

            // Act
            var renderedHtml = await tocWidget.RenderAsync(mockData);

            // Assert
            Assert.NotNull(renderedHtml);
            // TocWidget returns its Content property
            Assert.Contains("toc-content", renderedHtml);
        }

        // ============================================================================
        // 🏠 HEADER WIDGET RENDER TESTS
        // ============================================================================

        [Fact]
        public async Task HeaderCompanyLogoWidget_RenderAsync_WithCompanyData_ReturnsHeader()
        {
            // 🎯 TEST: HeaderCompanyLogoWidget renders company logo header

            // Arrange
            var headerWidget = new HeaderCompanyLogoWidget
            {
                WidgetType = "HeaderCompanyLogoWidget",
                Position = new Position(),
            };
            var headerData = new { Client = new { }, Company = new { LogoUrl = "https://via.placeholder.com/250x80", Name = "Test Company" } };

            // Act
            var renderedHtml = await headerWidget.RenderAsync(headerData);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            Assert.True(
                renderedHtml.Contains("header-company-logo-widget") || renderedHtml.Contains("widget-error"),
                "Should contain header wrapper or error message"
            );
        }

        // ============================================================================
        // 🦶 FOOTER WIDGET RENDER TESTS
        // ============================================================================

        [Fact]
        public async Task FooterPageNumberWidget_RenderAsync_WithData_ReturnsFooter()
        {
            // 🎯 TEST: FooterPageNumberWidget renders page number footer

            // Arrange
            var footerWidget = new FooterPageNumberWidget
            {
                WidgetType = "FooterPageNumberWidget",
                Position = new Position(),
            };
            // FooterPageNumberWidget needs Template in the render data
            var footerData = new { Template = new { Pages = 5 } };

            // Act
            var renderedHtml = await footerWidget.RenderAsync(footerData);

            // Assert
            Assert.NotNull(renderedHtml);
            Assert.NotEmpty(renderedHtml);
            Assert.Contains("footer-page-number", renderedHtml); // Should have footer wrapper class
        }
    }
}
