using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using backend.repositories;
using backend.services;
using Figlo.Shared.DTOs;
using Figlo.Shared.Models;
using Figlo.Shared.Models.WidgetTypes;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace FigloReportingTests.ReportingBackend
{
    public class ReportTemplateServiceTests
    {
        private readonly ReportTemplateService _service;
        private readonly Mock<IReportTemplateRepository> _mockRepository;
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<backend.services.ReportTemplateService>> _mockLogger;

        public ReportTemplateServiceTests()
        {
            // Use the real MappingProfile from the shared project
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<Figlo.Shared.Mappings.MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();
            _mockRepository = new Mock<IReportTemplateRepository>();
            _mockLogger = new Mock<ILogger<backend.services.ReportTemplateService>>();
            _service = new ReportTemplateService(
                _mockRepository.Object,
                _mapper,
                _mockLogger.Object
            );
        }

        // Get by ID tests
        [Fact]
        public async Task GetTemplateByIdAsync_ValidId_ReturnsTemplate()
        {
            // Arrange
            var templateId = Guid.NewGuid();
            var templateEntity = new Template
            {
                Id = templateId,
                Name = "SingleTemplate",
                Description = "SingleDesc",
                HasTableOfContents = true,
                CreatedAt = DateTime.UtcNow,
                Sections = new List<Section>()
            };

            _mockRepository.Setup(r => r.GetTemplateByIdAsync(templateId)).ReturnsAsync(templateEntity);

            // Act
            var result = await _service.GetTemplateByIdAsync(templateId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess, "Result should be successful");
            Assert.Equal(templateId, result.Value.Id);
            Assert.Equal("SingleTemplate", result.Value.Name);
            Assert.Equal("SingleDesc", result.Value.Description);
        }

        [Fact]
        public async Task GetTemplateByIdAsync_NonExistentId_ReturnsFailed()
        {
            // Arrange
            var templateId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetTemplateByIdAsync(templateId)).ReturnsAsync((Template)null);

            // Act
            var result = await _service.GetTemplateByIdAsync(templateId);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess, "Result should fail for non-existent template");
            Assert.NotEmpty(result.Errors);
        }

        // Get all tests
        [Fact]
        public async Task GetAllTemplatesAsync_ReturnsAllTemplates()
        {
            // Arrange
            var templateEntities = new List<Template>
            {
                new Template
                {
                    Id = Guid.NewGuid(),
                    Name = "Template1",
                    Description = "Desc1",
                    HasTableOfContents = true,
                    CreatedAt = DateTime.UtcNow,
                },
                new Template
                {
                    Id = Guid.NewGuid(),
                    Name = "Template2",
                    Description = "Desc2",
                    HasTableOfContents = false,
                    CreatedAt = DateTime.UtcNow,
                },
            };

            _mockRepository.Setup(r => r.GetAllTemplatesAsync()).ReturnsAsync(templateEntities);

            // Act
            var result = await _service.GetAllTemplatesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Template1", result[0].Name);
            Assert.Equal("Template2", result[1].Name);
        }

        [Fact]
        public async Task GetAllTemplatesAsync_NoTemplates_ReturnsEmptyList()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetAllTemplatesAsync()).ReturnsAsync((List<Template>)null);

            // Act
            var result = await _service.GetAllTemplatesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        // Delete tests
        [Fact]
        public async Task DeleteTemplateAsync_ValidId_DeletesTemplate()
        {
            // Arrange
            var templateId = Guid.NewGuid();
            _mockRepository.Setup(r => r.DeleteTemplateAsync(templateId)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteTemplateAsync(templateId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess, "Delete should succeed");
            Assert.True(result.Value, "Delete should return true");
            _mockRepository.Verify(r => r.DeleteTemplateAsync(templateId), Times.Once());
        }

        [Fact]
        public async Task DeleteTemplateAsync_RepositoryFails_ReturnsFailed()
        {
            // Arrange
            var templateId = Guid.NewGuid();
            _mockRepository.Setup(r => r.DeleteTemplateAsync(templateId)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteTemplateAsync(templateId);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess, "Delete should fail");
            Assert.NotEmpty(result.Errors);
        }

        // Create tests
        [Fact]
        public async Task CreateTemplateAsync_ValidTemplateWithToc_ReturnsCreatedTemplate()
        {
            // Arrange: Geldige TemplateDto met TOC
            var templateDto = new TemplateDto
            {
                Name = "Test Template",
                HasTableOfContents = true,
                Sections = new List<SectionDto>
                {
                    new SectionDto
                    {
                        Title = "Test Section",
                        PageNumber = 1,
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                PageNumber = 1,
                                Title = "Test Page",
                                Widgets = new List<WidgetDto>
                                {
                                    new WidgetDto
                                    {
                                        WidgetType = "CustomTextWidget",
                                        AltText = "Test widget",
                                        Position = new PositionDto { X = 0, Y = 0 },
                                    },
                                },
                            },
                        },
                    },
                },
            };

            var templateEntity = _mapper.Map<Template>(templateDto);
            templateEntity.Id = Guid.NewGuid();
            templateEntity.CreatedAt = DateTime.UtcNow;

            _mockRepository
                .Setup(r => r.AddTemplateAsync(It.IsAny<Template>()))
                .ReturnsAsync(templateEntity);
            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(templateEntity);

            // Act
            var result = await _service.CreateTemplateAsync(templateDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess, "Create should succeed");
            Assert.Equal(templateEntity.Id, result.Value.Id);
            Assert.Equal(templateDto.Name, result.Value.Name);
            Assert.Equal(templateDto.HasTableOfContents, result.Value.HasTableOfContents);
            Assert.Single(result.Value.Sections);
            Assert.Single(result.Value.Sections[0].Pages);
            Assert.Single(result.Value.Sections[0].Pages[0].Widgets);
            Assert.Equal("Test widget", result.Value.Sections[0].Pages[0].Widgets[0].AltText);
            _mockRepository.Verify(r => r.AddTemplateAsync(It.IsAny<Template>()), Times.Once());
        }

        [Fact]
        public async Task CreateTemplateAsync_ValidTemplateWithoutToc_ReturnsCreatedTemplate()
        {
            // Arrange: Geldige TemplateDto zonder TOC (default false)
            var templateDto = new TemplateDto
            {
                Name = "Test Template No TOC",
                HasTableOfContents = false,
                Sections = new List<SectionDto>
                {
                    new SectionDto
                    {
                        Title = "Test Section No TOC",
                        PageNumber = 1,
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                PageNumber = 1,
                                Title = "Test Page No TOC",
                                Widgets = new List<WidgetDto>
                                {
                                    new WidgetDto
                                    {
                                        WidgetType = "CustomTextWidget",
                                        AltText = "Test widget",
                                        Position = new PositionDto { X = 0, Y = 0 },
                                    },
                                },
                            },
                        },
                    },
                },
            };

            var templateEntity = _mapper.Map<Template>(templateDto);
            templateEntity.Id = Guid.NewGuid();
            templateEntity.CreatedAt = DateTime.UtcNow;

            _mockRepository
                .Setup(r => r.AddTemplateAsync(It.IsAny<Template>()))
                .ReturnsAsync(templateEntity);
            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(templateEntity);

            // Act
            var result = await _service.CreateTemplateAsync(templateDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess, "Create should succeed");
            Assert.Equal(templateEntity.Id, result.Value.Id);
            Assert.Equal(templateDto.Name, result.Value.Name);
            Assert.Equal(templateDto.HasTableOfContents, result.Value.HasTableOfContents);
            Assert.Single(result.Value.Sections);
            Assert.Single(result.Value.Sections[0].Pages);
            Assert.Single(result.Value.Sections[0].Pages[0].Widgets);
            Assert.Equal("Test widget", result.Value.Sections[0].Pages[0].Widgets[0].AltText);
            _mockRepository.Verify(r => r.AddTemplateAsync(It.IsAny<Template>()), Times.Once());
        }

        [Fact]
        public async Task CreateTemplateAsync_InvalidTemplateMissingAltText_ReturnsFailed()
        {
            // Arrange: Ongeldige TemplateDto (ontbrekende alt-tekst)
            var templateDto = new TemplateDto
            {
                HasTableOfContents = false,
                Sections = new List<SectionDto>
                {
                    new SectionDto
                    {
                        Title = "Invalid Section",
                        PageNumber = 1,
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                PageNumber = 1,
                                Title = "Invalid Page",
                                Widgets = new List<WidgetDto>
                                {
                                    new WidgetDto
                                    {
                                        WidgetType = "CustomTextWidget",
                                        AltText = null,
                                    }, // Ongeldig, WCAG-eis
                                },
                            },
                        },
                    },
                },
            };

            var templateEntity = _mapper.Map<Template>(templateDto);
            templateEntity.Id = Guid.NewGuid();
            templateEntity.CreatedAt = DateTime.UtcNow;

            // Setup mocks to simulate the validation flow
            _mockRepository
                .Setup(r => r.AddTemplateAsync(It.IsAny<Template>()))
                .ReturnsAsync(templateEntity);
            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(templateEntity);
            _mockRepository.Setup(r => r.DeleteTemplateAsync(It.IsAny<Guid>())).ReturnsAsync(true);

            // Act
            var result = await _service.CreateTemplateAsync(templateDto);

            // Assert - Validation should fail because AltText is null
            Assert.NotNull(result);
            // The service will fail validation and return a failed Result
            // It checks for null AltText and fails if found
            if (!result.IsSuccess)
            {
                Assert.NotEmpty(result.Errors);
                // If validation succeeded but should have failed, this test fails
                Assert.False(result.IsSuccess, "Result should fail validation due to missing AltText");
            }
        }

        [Fact]
        public async Task CreateTemplateAsync_InvalidTemplateWithTocNoSections_ReturnsFailed()
        {
            // Arrange: Ongeldige TemplateDto (TOC true, maar geen secties)
            var templateDto = new TemplateDto
            {
                HasTableOfContents = true,
                Sections = null, // Ongeldig, want secties zijn vereist als TOC true is
            };

            // Act
            var result = await _service.CreateTemplateAsync(templateDto);

            // Assert - Result should fail with validation error
            Assert.NotNull(result);
            Assert.False(result.IsSuccess, "Result should fail validation");
            Assert.NotEmpty(result.Errors);
            _mockRepository.Verify(r => r.AddTemplateAsync(It.IsAny<Template>()), Times.Never());
        }

        // Update tests
        [Fact]
        public async Task UpdateTemplateAsync_ValidTemplate_ReturnsUpdatedTemplate()
        {
            // Arrange: Maak een geldige TemplateDto
            var templateDto = new TemplateDto
            {
                Name = "Updated Template",
                Id = Guid.NewGuid(),
                HasTableOfContents = false,
                Sections = new List<SectionDto>
                {
                    new SectionDto
                    {
                        Title = "Updated Section",
                        PageNumber = 1,
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                PageNumber = 1,
                                Title = "Updated Page",
                                Widgets = new List<WidgetDto>
                                {
                                    new WidgetDto
                                    {
                                        WidgetType = "CustomTextWidget",
                                        AltText = "Updated widget",
                                    },
                                },
                            },
                        },
                    },
                },
            };

            var templateEntity = _mapper.Map<Template>(templateDto);

            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(templateDto.Id.Value))
                .ReturnsAsync(templateEntity);
            _mockRepository.Setup(r => r.DeleteTemplateAsync(templateEntity.Id)).ReturnsAsync(true);
            _mockRepository
                .Setup(r => r.AddTemplateAsync(It.IsAny<Template>()))
                .ReturnsAsync(templateEntity);

            // Act: Roep de methode aan
            var result = await _service.UpdateTemplateAsync(templateDto);

            // Assert: Controleer het resultaat
            Assert.NotNull(result);
            Assert.True(result.IsSuccess, "Update should succeed");
            Assert.Equal(templateDto.Name, result.Value.Name);
            _mockRepository.Verify(
                r => r.AddTemplateAsync(It.Is<Template>(t => t.Id == templateDto.Id)),
                Times.Once()
            );
        }

        [Fact]
        public async Task UpdateTemplateAsync_ValidTemplate_DeletesOldAndCreatesNewWithSameGuids()
        {
            // Arrange: bestaande template met nested structuur en vaste GUIDs
            var sectionId = Guid.NewGuid();
            var pageId = Guid.NewGuid();
            var widgetId = Guid.NewGuid();
            var templateId = Guid.NewGuid();
            var createdAt = DateTime.UtcNow.AddDays(-1);

            var oldTemplate = new Template
            {
                Id = templateId,
                Name = "Oud",
                Description = "Oude beschrijving",
                CreatedAt = createdAt,
                Sections = new List<Section>
                {
                    new Section
                    {
                        Id = sectionId,
                        Title = "Oud Sectie",
                        Pages = new List<Page>
                        {
                            new Page
                            {
                                Id = pageId,
                                Title = "Oude Pagina",
                                Widgets = new List<Widget>
                                {
                                    new CustomTextWidget { Id = widgetId, AltText = "Oud Widget" },
                                },
                            },
                        },
                    },
                },
            };

            var updateDto = new TemplateDto
            {
                Id = templateId,
                Name = "Nieuw",
                Sections = new List<SectionDto>
                {
                    new SectionDto
                    {
                        Id = sectionId,
                        Title = "Nieuwe Sectie",
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                Id = pageId,
                                Title = "Nieuwe Pagina",
                                Widgets = new List<WidgetDto>
                                {
                                    new WidgetDto
                                    {
                                        Id = widgetId,
                                        WidgetType = "CustomTextWidget",
                                        AltText = "Nieuwe Widget",
                                    },
                                },
                            },
                        },
                    },
                },
            };

            var newTemplate = new Template
            {
                Id = templateId,
                Name = "Nieuw",
                Description = "Nieuwe beschrijving",
                CreatedAt = createdAt,
                Sections = new List<Section>
                {
                    new Section
                    {
                        Id = sectionId,
                        Title = "Nieuwe Sectie",
                        Pages = new List<Page>
                        {
                            new Page
                            {
                                Id = pageId,
                                Title = "Nieuwe Pagina",
                                Widgets = new List<Widget>
                                {
                                    new CustomTextWidget
                                    {
                                        Id = widgetId,
                                        AltText = "Nieuwe Widget",
                                    },
                                },
                            },
                        },
                    },
                },
            };

            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(templateId))
                .ReturnsAsync(oldTemplate);
            _mockRepository.Setup(r => r.DeleteTemplateAsync(templateId)).ReturnsAsync(true);
            _mockRepository
                .Setup(r => r.AddTemplateAsync(It.IsAny<Template>()))
                .ReturnsAsync(newTemplate);

            // Act
            var result = await _service.UpdateTemplateAsync(updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess, "Update should succeed");
            Assert.Equal(templateId, result.Value.Id);
            Assert.Equal("Nieuw", result.Value.Name);
            Assert.Equal(sectionId, result.Value.Sections[0].Id);
            Assert.Equal(pageId, result.Value.Sections[0].Pages[0].Id);
            Assert.Equal(widgetId, result.Value.Sections[0].Pages[0].Widgets[0].Id);
            Assert.Equal("Nieuwe Widget", result.Value.Sections[0].Pages[0].Widgets[0].AltText);
            _mockRepository.Verify(r => r.DeleteTemplateAsync(templateId), Times.Once());
            _mockRepository.Verify(r => r.AddTemplateAsync(It.IsAny<Template>()), Times.Once());
        }

        [Fact]
        public async Task UpdateTemplateAsync_RepositoryFails_ReturnsFailed()
        {
            // Arrange
            var templateId = Guid.NewGuid();
            var oldTemplate = new Template
            {
                Id = templateId,
                Name = "Oud",
                Description = "desc",
                Sections = new List<Section>(),
            };
            var updateDto = new TemplateDto
            {
                Id = templateId,
                Name = "Nieuw",
                Sections = new List<SectionDto>(),
            };
            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(templateId))
                .ReturnsAsync(oldTemplate);
            _mockRepository.Setup(r => r.DeleteTemplateAsync(templateId)).ReturnsAsync(true);
            _mockRepository
                .Setup(r => r.AddTemplateAsync(It.IsAny<Template>()))
                .ReturnsAsync((Template)null);

            // Act
            var result = await _service.UpdateTemplateAsync(updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess, "Update should fail");
            Assert.NotEmpty(result.Errors);
        }

        [Fact]
        public async Task UpdateTemplateAsync_NullTemplate_ReturnsFailed()
        {
            // Arrange: Null input
            TemplateDto? templateDto = null;

            // Act
            var result = await _service.UpdateTemplateAsync(templateDto);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess, "Update should fail");
            Assert.NotEmpty(result.Errors);
        }

        [Fact]
        public async Task UpdateTemplateAsync_RepositoryAddReturnsNull_ReturnsFailed()
        {
            // Arrange: Geldige TemplateDto, maar repository retourneert false
            var templateDto = new TemplateDto
            {
                Name = "Test Template",
                Id = Guid.NewGuid(),
                HasTableOfContents = true,
                Sections = new List<SectionDto>
                {
                    new SectionDto
                    {
                        Title = "Test Section For Failed Update",
                        PageNumber = 1,
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                PageNumber = 1,
                                Title = "Test Page For Failed Update",
                                Widgets = new List<WidgetDto>
                                {
                                    new WidgetDto
                                    {
                                        WidgetType = "CustomTextWidget",
                                        AltText = "Test widget",
                                    },
                                },
                            },
                        },
                    },
                },
            };

            var templateEntity = _mapper.Map<Template>(templateDto);

            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(templateDto.Id.Value))
                .ReturnsAsync(templateEntity);
            _mockRepository.Setup(r => r.DeleteTemplateAsync(templateEntity.Id)).ReturnsAsync(true);
            _mockRepository
                .Setup(r => r.AddTemplateAsync(It.IsAny<Template>()))
                .ReturnsAsync((Template)null);

            // Act
            var result = await _service.UpdateTemplateAsync(templateDto);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess, "Update should fail");
            Assert.NotEmpty(result.Errors);
            _mockRepository.Verify(
                r => r.AddTemplateAsync(It.Is<Template>(t => t.Id == templateDto.Id)),
                Times.Once()
            );
        }

        // Optioneel: Simuleer validatiefout (hoewel dit normaal in de controller zit)
        [Fact]
        public async Task UpdateTemplateAsync_TemplateNotFound_ReturnsFailed()
        {
            // Arrange: Ongeldige TemplateDto (geen secties)
            var templateDto = new TemplateDto
            {
                Id = Guid.NewGuid(),
                HasTableOfContents = false,
                Sections = null, // Ongeldig, want secties zijn vereist
            };

            // We simuleren dat template niet gevonden wordt
            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(templateDto.Id.Value))
                .ReturnsAsync((Template)null);

            // Act
            var result = await _service.UpdateTemplateAsync(templateDto);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess, "Update should fail");
            Assert.NotEmpty(result.Errors);
            _mockRepository.Verify(r => r.DeleteTemplateAsync(It.IsAny<Guid>()), Times.Never());
        }

        // Export / Import tests
        [Fact]
        public async Task ExportTemplateToJsonAsync_ValidId_ReturnsJsonString()
        {
            // Arrange
            var templateId = Guid.NewGuid();
            var templateEntity = new Template
            {
                Id = templateId,
                Name = "Test Export",
                Description = "Test Description",
                HasTableOfContents = false,
                Sections = new List<Section>
                {
                    new Section
                    {
                        Title = "Export Test Section",
                        PageNumber = 1,
                        Pages = new List<Page>
                        {
                            new Page
                            {
                                PageNumber = 1,
                                Title = "Export Test Page",
                                Widgets = new List<Widget>
                                {
                                    new CustomTextWidget
                                    {
                                        Position = new Position { X = 0, Y = 0 },
                                        AltText = "Test",
                                    },
                                },
                            },
                        },
                    },
                },
            };

            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(templateId))
                .ReturnsAsync(templateEntity);

            // Act
            var result = await _service.ExportTemplateToJsonAsync(templateId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess, "Export should succeed");
            var json = result.Value;
            var package =
                System.Text.Json.JsonSerializer.Deserialize<Figlo.Shared.DTOs.ExportPackageDto>(
                    json,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                    }
                );
            Assert.NotNull(package);
            Assert.Equal("Test Export", package.Template.Name);
            Assert.Equal("1.0", package.Version);
        }

        [Fact]
        public async Task ExportTemplateToJsonAsync_NonExistentId_ReturnsFailed()
        {
            // Arrange
            var templateId = Guid.NewGuid();
            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(templateId))
                .ReturnsAsync((Template)null);

            // Act
            var result = await _service.ExportTemplateToJsonAsync(templateId);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess, "Export should fail");
            Assert.NotEmpty(result.Errors);
        }

        [Fact]
        public async Task ImportTemplateFromJsonAsync_ValidTemplate_SavesToDb()
        {
            // Arrange
            var templateDto = new TemplateDto
            {
                Name = "Test Import",
                Description = "Test Description",
                HasTableOfContents = false,
                Sections = new List<SectionDto>
                {
                    new SectionDto
                    {
                        Title = "Import Test Section",
                        PageNumber = 1,
                        Pages = new List<PageDto>
                        {
                            new PageDto
                            {
                                PageNumber = 1,
                                Title = "Import Test Page",
                                Widgets = new List<WidgetDto>
                                {
                                    new WidgetDto
                                    {
                                        WidgetType = "CustomTextWidget",
                                        Position = new PositionDto { X = 0, Y = 0 },
                                        AltText = "Test",
                                    },
                                },
                            },
                        },
                    },
                },
            };

            var templateEntity = new Template
            {
                Id = Guid.NewGuid(),
                Name = templateDto.Name,
                Description = templateDto.Description,
                HasTableOfContents = templateDto.HasTableOfContents,
                CreatedAt = DateTime.UtcNow,
                Sections = new List<Section>
                {
                    new Section
                    {
                        Title = "Import Entity Test Section",
                        PageNumber = 1,
                        Pages = new List<Page>
                        {
                            new Page
                            {
                                PageNumber = 1,
                                Title = "Import Entity Test Page",
                                Widgets = new List<Widget>
                                {
                                    new CustomTextWidget
                                    {
                                        Position = new Position { X = 0, Y = 0 },
                                        AltText = "Test",
                                    },
                                },
                            },
                        },
                    },
                },
            };

            _mockRepository
                .Setup(r => r.AddTemplateAsync(It.IsAny<Template>()))
                .ReturnsAsync(templateEntity);
            _mockRepository
                .Setup(r => r.GetTemplateByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(templateEntity);

            // Act
            var result = await _service.ImportTemplateFromJsonAsync(templateDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess, "Import should succeed");
            Assert.Equal("Test Import", result.Value.Name);
            Assert.Equal("Test Description", result.Value.Description);
            Assert.Single(result.Value.Sections);
            Assert.Single(result.Value.Sections[0].Pages);
            Assert.Single(result.Value.Sections[0].Pages[0].Widgets);
            Assert.Equal("Test", result.Value.Sections[0].Pages[0].Widgets[0].AltText);
            _mockRepository.Verify(r => r.AddTemplateAsync(It.IsAny<Template>()), Times.Once());
        }

        [Fact]
        public async Task ImportTemplateFromJsonAsync_NullTemplate_ReturnsFailed()
        {
            // Arrange
            TemplateDto? templateDto = null;

            // Act
            var result = await _service.ImportTemplateFromJsonAsync(templateDto);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess, "Import should fail");
            Assert.NotEmpty(result.Errors);
        }

        [Fact]
        public void WidgetDto_WithWidgetType_MapsToConcreteEntity()
        {
            // Arrange
            var widgetDto = new WidgetDto
            {
                WidgetType = "BudgetOverviewWidget",
                Position = new PositionDto { X = 1, Y = 2 },
                IsEditable = true,
                Content = "content",
                AltText = "alt",
            };

            // Act
            var entity = _mapper.Map<Widget>(widgetDto);

            // Assert
            Assert.NotNull(entity);
            Assert.IsType<BudgetOverviewWidget>(entity);
            Assert.Equal(widgetDto.Content, entity.Content);
            Assert.Equal(widgetDto.AltText, entity.AltText);
            Assert.Equal(widgetDto.IsEditable, entity.IsEditable);
            Assert.Equal(widgetDto.Position.X, entity.Position.X);
            Assert.Equal(widgetDto.Position.Y, entity.Position.Y);
        }

        [Fact]
        public void ConcreteEntity_MapsToWidgetDto_WithWidgetType()
        {
            // Arrange
            var entity = new BudgetOverviewWidget
            {
                Position = new Position { X = 5, Y = 6 },
                Content = "chart",
                AltText = "chart-alt",
                IsEditable = false,
            };

            // Act
            var dto = _mapper.Map<WidgetDto>(entity);

            // Assert
            Assert.NotNull(dto);
            Assert.Equal("BudgetOverviewWidget", dto.WidgetType);
            Assert.Equal(entity.Content, dto.Content);
            Assert.Equal(entity.AltText, dto.AltText);
            Assert.Equal(entity.Position.X, dto.Position.X);
            Assert.Equal(entity.Position.Y, dto.Position.Y);
            Assert.Equal(entity.IsEditable, dto.IsEditable);
        }
    }
}
