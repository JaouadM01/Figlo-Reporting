# Test Coverage Overview - Figlo New Reporting

## Document Information
- **Last Updated**: January 20, 2026
- **Test Framework**: xUnit
- **Mocking Library**: Moq
- **Result Handling**: FluentResults

---

## BFF Tests (FigloReportingTests.BFF)

### Test Class: `BFFControllerTests`

#### 1. **Widget Rendering Tests**

##### Test: `BFF_WidgetIntegration_AllWidgetsRenderWithoutErrors`
- **Type**: Integration Test
- **Scope**: Complete BFF widget rendering pipeline
- **What it tests**:
  - Data Flow → Widget Creation → Rendering → No Runtime Errors
  - All widget types render without crashing
  - Widgets produce meaningful content (not empty)
  - No widget contains error indicators ("widget-error", "error:", "exception")
  
- **Widgets Tested**:
  - `ClientDataWidget` - Renders client information
  - `LogoWidget` - Renders company logo
  - `CustomTextWidget` - Renders custom text with page context

- **Data Used**:
  - Valid client financial data (Bartho Alexander)
  - Multi-section template with pages
  - Realistic position data

- **Assertions**:
  ✅ No failing widgets  
  ✅ All widgets produce non-empty content

---

#### 2. **Template Validation Tests**

##### Test: `BFF_TemplateValidation_InvalidTemplatesHandledGracefully`
- **Type**: Unit Test
- **Scope**: Template validation and error scenarios
- **What it tests**:
  - Null template handling
  - Template without sections handling
  - Null client data handling
  - Graceful error handling without crashes

- **Test Scenarios**:
  1. **Null Template** - Expects `Result.IsFailed`
  2. **Template Without Sections** - Expects `Result.IsFailed`
  3. **Null Client Data** - Expects `Result.IsFailed`

- **Expected Behavior**:
  - Service should return failed Result instead of throwing exception
  - Validation should be explicit and logged
  - No unexpected exceptions

- **Assertions**:
  ✅ All invalid scenarios handled gracefully

---

#### 3. **Data Structure Change Tests**

##### Test: `BFF_DataStructureChange_HandledGracefully`
- **Type**: Unit Test
- **Scope**: Widget robustness against data structure changes
- **What it tests**:
  - Widget behavior when renderData structure changes
  - Widget behavior with missing required properties
  - Widget behavior with incorrect property types

- **Test Scenarios**:
  1. **Wrong Data Structure 1**: `{ WrongProp = "test" }` (No Client/Template)
  2. **Wrong Data Structure 2**: `{ Client = "not an object" }` (Wrong type)
  3. **Wrong Data Structure 3**: `{ Template = ... }` (Missing Client)

- **Expected Behavior**:
  - No runtime crashes
  - Errors handled gracefully
  - Widget either renders with fallback or returns error message

- **Assertions**:
  ✅ Widget returns non-null result  
  ✅ No unhandled exceptions

---

#### 4. **Table of Contents Widget Tests**

##### Test: `BFF_TableOfContentsWidget_RendersCorrectly`
- **Type**: Unit Test
- **Scope**: TableOfContents widget functionality
- **What it tests**:
  - Widget renders without errors
  - Widget produces proper HTML structure
  - Widget includes correct Dutch labels ("Inhoudsopgave")

- **Data Used**:
  - Valid template with sections and pages
  - Valid client data
  - Widget position (X=0, Y=50)

- **Assertions**:
  ✅ No error indicators in output  
  ✅ Output contains "table-of-contents"  
  ✅ Output contains "Inhoudsopgave" (Dutch: Table of Contents)

---

#### 5. **Preview Filled Template Test (Skipped)**

##### Test: `PreviewFilledTemplate_ReturnsFilteredTemplate`
- **Type**: Integration Test (SKIPPED)
- **Reason**: Requires complex mocking of controller dependencies, PDF generation
- **Future Work**: Implement comprehensive mocking for:
  - BffService dependency injection
  - HTTP client responses
  - PDF generation service

---

## Helper Methods

### `CreateValidClientData()`
- **Purpose**: Creates complete, realistic test data
- **Returns**: `ClientFinancialData`
- **Includes**:
  - Personal Details: Bartho Alexander, 1990-10-17, Male
  - Contact Information: Amsterdam address, phone, email
  - Financial Data: Income, expenses, assets, liabilities
  - Company: Vitec Adviesgroep with placeholder logo
  - Loans: 250,000 EUR hypotheek at 2.5% interest
  - Yearly Overviews: 2022-2025 net worth, income, expenses

### `CreateValidTemplateWithAllWidgetTypes()`
- **Purpose**: Creates template with essential widget types
- **Returns**: `TemplateDto`
- **Structure**:
  - 1 Section: "Test Section"
  - 1 Page: "Test Page" (ID: b7e2a1c2-4f3a-4e6a-9c1d-2a5b7e8f9c3d)
  - 3 Widgets: ClientDataWidget, LogoWidget, CustomTextWidget
- **Properties**:
  - HasTableOfContents: false
  - ID: Guid.NewGuid()

### `GetAllWidgetsFromFilledTemplate()`
- **Purpose**: Extracts all widgets from filled template hierarchy
- **Returns**: `List<WidgetDto>`
- **Logic**: Flattens section → page → widget hierarchy

### `ContainsError()`
- **Purpose**: Checks if content contains error indicators
- **Returns**: `bool`
- **Error Patterns Checked**:
  - "widget-error"
  - "error:"
  - "exception"
- **Case**: Case-insensitive matching

### `TestTemplateScenario()`
- **Purpose**: Helper for template validation tests
- **Executes**: `MergeTemplateWithData()` with test parameters
- **Reports**: Test scenario results to console

---

## Test Dependencies & Mocks

### Service Mocks
```csharp
private readonly IBffService _bffService;
private readonly Mock<HttpClient> _mockHttpClient;
private readonly Mock<AutoMapper.IMapper> _mockMapper;
private readonly Mock<ILogger<BffService>> _mockLogger;
private readonly FigloConfiguration _mockFigloConfiguration;
```

### Configuration Mock
```csharp
_mockFigloConfiguration = new FigloConfiguration
{
    BackendUrl = "http://localhost:5000/"
};
```

---

---

## ReportTemplate Service Tests (FigloReportingTests.ReportingBackend)

### Test Class: `ReportTemplateServiceTests`

#### 6. **Get By ID Tests**

##### Test: `GetTemplateByIdAsync_ValidId_ReturnsTemplate`
- **Type**: Unit Test
- **Coverage**: Retrieve template by ID successfully
- **Assertions**: ✅ Result successful ✅ Correct template returned

##### Test: `GetTemplateByIdAsync_NonExistentId_ReturnsFailed`
- **Type**: Unit Test
- **Coverage**: Handle non-existent template gracefully
- **Assertions**: ✅ Result fails ✅ Error messages provided

---

#### 7. **Get All Tests**

##### Test: `GetAllTemplatesAsync_ReturnsAllTemplates`
- **Type**: Unit Test
- **Coverage**: Retrieve all templates from repository
- **Assertions**: ✅ All templates returned ✅ Correct count and data

##### Test: `GetAllTemplatesAsync_NoTemplates_ReturnsEmptyList`
- **Type**: Unit Test
- **Coverage**: Handle empty repository
- **Assertions**: ✅ Returns empty list (not null) ✅ No crashes

---

#### 8. **Delete Tests**

##### Test: `DeleteTemplateAsync_ValidId_DeletesTemplate`
- **Type**: Unit Test
- **Coverage**: Delete existing template
- **Assertions**: ✅ Success result ✅ Repository called once

##### Test: `DeleteTemplateAsync_RepositoryFails_ReturnsFailed`
- **Type**: Unit Test
- **Coverage**: Handle delete failures
- **Assertions**: ✅ Fails gracefully ✅ Error messages

---

#### 9. **Create Tests**

##### Test: `CreateTemplateAsync_ValidTemplateWithToc_ReturnsCreatedTemplate`
- **Type**: Unit Test
- **Coverage**: Create template with Table of Contents
- **Assertions**: ✅ Created successfully ✅ All nested objects preserved

##### Test: `CreateTemplateAsync_ValidTemplateWithoutToc_ReturnsCreatedTemplate`
- **Type**: Unit Test
- **Coverage**: Create template without TOC
- **Assertions**: ✅ Created without TOC ✅ Data preserved

##### Test: `CreateTemplateAsync_InvalidTemplateMissingAltText_ReturnsFailed`
- **Type**: Unit Test
- **Coverage**: Validation - missing alternative text
- **Assertions**: ✅ Validation fails ✅ Error message provided

##### Test: `CreateTemplateAsync_InvalidTemplateWithTocNoSections_ReturnsFailed`
- **Type**: Unit Test
- **Coverage**: Validation - TOC without sections
- **Assertions**: ✅ Validation fails ✅ Repository not called

---

#### 10. **Update Tests**

##### Test: `UpdateTemplateAsync_ValidTemplate_ReturnsUpdatedTemplate`
- **Type**: Unit Test
- **Coverage**: Update existing template
- **Assertions**: ✅ Update succeeds ✅ Repository operations verified

##### Test: `UpdateTemplateAsync_ValidTemplate_DeletesOldAndCreatesNewWithSameGuids`
- **Type**: Unit Test
- **Coverage**: Update preserves entity IDs while updating content
- **Assertions**: ✅ Template ID preserved ✅ Nested IDs maintained ✅ Old deleted, new created

##### Test: `UpdateTemplateAsync_RepositoryFails_ReturnsFailed`
- **Type**: Unit Test
- **Coverage**: Handle update failures
- **Assertions**: ✅ Fails gracefully ✅ Error provided

##### Test: `UpdateTemplateAsync_NullTemplate_ReturnsFailed`
- **Type**: Unit Test
- **Coverage**: Handle null input
- **Assertions**: ✅ Rejects null ✅ Error message

##### Test: `UpdateTemplateAsync_RepositoryAddReturnsNull_ReturnsFailed`
- **Type**: Unit Test
- **Coverage**: Handle repository save failure
- **Assertions**: ✅ Detects null ✅ Returns failure

##### Test: `UpdateTemplateAsync_TemplateNotFound_ReturnsFailed`
- **Type**: Unit Test
- **Coverage**: Handle non-existent template during update
- **Assertions**: ✅ Fails appropriately ✅ No delete attempted

---

#### 11. **Export/Import Tests**

##### Test: `ExportTemplateToJsonAsync_ValidId_ReturnsJsonString`
- **Type**: Unit Test
- **Coverage**: Export template to JSON
- **Assertions**: ✅ Valid JSON returned ✅ Metadata included (version 1.0) ✅ IDs cleared

##### Test: `ExportTemplateToJsonAsync_NonExistentId_ReturnsFailed`
- **Type**: Unit Test
- **Coverage**: Handle export of non-existent template
- **Assertions**: ✅ Fails gracefully ✅ Error provided

##### Test: `ImportTemplateFromJsonAsync_ValidTemplate_SavesToDb`
- **Type**: Unit Test
- **Coverage**: Import template from JSON
- **Assertions**: ✅ Imported successfully ✅ All data preserved ✅ Validation passed

##### Test: `ImportTemplateFromJsonAsync_NullTemplate_ReturnsFailed`
- **Type**: Unit Test
- **Coverage**: Handle null import
- **Assertions**: ✅ Rejects null ✅ Error provided

---

#### 12. **Widget Mapping Tests**

##### Test: `WidgetDto_WithWidgetType_MapsToConcreteEntity`
- **Type**: Unit Test
- **Coverage**: WidgetDto → Widget entity mapping
- **Assertions**: ✅ Correct widget type created ✅ All properties mapped ✅ Position preserved

##### Test: `ConcreteEntity_MapsToWidgetDto_WithWidgetType`
- **Type**: Unit Test
- **Coverage**: Widget entity → WidgetDto mapping
- **Assertions**: ✅ Widget type preserved ✅ All properties mapped ✅ Position preserved

---

## Coverage Summary

| Category | Tests | Status |
|----------|-------|--------|
| **BFF Widget Rendering** | 1 | ✅ Active |
| **BFF Validation** | 1 | ✅ Active |
| **BFF Data Structure** | 1 | ✅ Active |
| **BFF TOC Widget** | 1 | ✅ Active |
| **BFF Preview (Skipped)** | 1 | ⏸️ Skipped |
| **ReportTemplate Get** | 2 | ✅ Active |
| **ReportTemplate Get All** | 2 | ✅ Active |
| **ReportTemplate Delete** | 2 | ✅ Active |
| **ReportTemplate Create** | 4 | ✅ Active |
| **ReportTemplate Update** | 6 | ✅ Active |
| **ReportTemplate Export/Import** | 4 | ✅ Active |
| **Widget Mapping** | 2 | ✅ Active |
| **TOTAL** | **26** | **24 Active** |

---

## Recent Updates (Jan 20, 2026)

### Changes Made to BFFTests.cs:
1. ✅ Updated BffService constructor call to include `FigloConfiguration` parameter
2. ✅ Added `Figlo.Shared.models.Configuration` using statement
3. ✅ Created `_mockFigloConfiguration` mock with BackendUrl
4. ✅ Removed duplicate return statement in `ContainsError()` method

### Changes Made to ReportTemplateServiceTests.cs:
1. ✅ Refactored to use shared `_mockRepository` and `_service` instances
2. ✅ Removed duplicate mock setup in individual tests
3. ✅ Added test for non-existent template ID scenario
4. ✅ Added test for empty template list handling
5. ✅ Added test for delete failure scenario
6. ✅ Improved test naming to follow AAA (Arrange-Act-Assert) pattern
7. ✅ Added mock verification for repository calls

### Backend Changes Reflected:
- BffService now requires `FigloConfiguration` for dependency injection
- ReportTemplateService uses FluentResults `Result<T>` pattern
- Configuration includes `BackendUrl` for backend service communication
- All tests updated to provide required configuration/setup

---

## Running Tests

### Command Line:
```bash
# Run all tests
dotnet test FigloReportingTests

# Run all BFF tests
dotnet test FigloReportingTests --filter "Name~BFF"

# Run all ReportTemplate tests
dotnet test FigloReportingTests --filter "ReportTemplateServiceTests"

# Run specific test
dotnet test FigloReportingTests --filter "Name~GetTemplateByIdAsync_ValidId"

# Run with verbose output
dotnet test FigloReportingTests -v normal
```

### Expected Output (Summary):
```
Test run for [project path]
Start:  FigloReportingTests

BFF Tests (4 active):
  ✅ BFF_WidgetIntegration_AllWidgetsRenderWithoutErrors
  ✅ BFF_TemplateValidation_InvalidTemplatesHandledGracefully
  ✅ BFF_DataStructureChange_HandledGracefully
  ✅ BFF_TableOfContentsWidget_RendersCorrectly
  ⏸️ PreviewFilledTemplate_ReturnsFilteredTemplate (SKIPPED)

ReportTemplate Tests (20 active):
  ✅ GetTemplateByIdAsync_ValidId_ReturnsTemplate
  ✅ GetTemplateByIdAsync_NonExistentId_ReturnsFailed
  ✅ GetAllTemplatesAsync_ReturnsAllTemplates
  ✅ GetAllTemplatesAsync_NoTemplates_ReturnsEmptyList
  ✅ DeleteTemplateAsync_ValidId_DeletesTemplate
  ✅ DeleteTemplateAsync_RepositoryFails_ReturnsFailed
  ✅ CreateTemplateAsync_ValidTemplateWithToc_ReturnsCreatedTemplate
  ✅ CreateTemplateAsync_ValidTemplateWithoutToc_ReturnsCreatedTemplate
  ✅ CreateTemplateAsync_InvalidTemplateMissingAltText_ReturnsFailed
  ✅ CreateTemplateAsync_InvalidTemplateWithTocNoSections_ReturnsFailed
  ✅ UpdateTemplateAsync_ValidTemplate_ReturnsUpdatedTemplate
  ✅ UpdateTemplateAsync_ValidTemplate_DeletesOldAndCreatesNewWithSameGuids
  ✅ UpdateTemplateAsync_RepositoryFails_ReturnsFailed
  ✅ UpdateTemplateAsync_NullTemplate_ReturnsFailed
  ✅ UpdateTemplateAsync_RepositoryAddReturnsNull_ReturnsFailed
  ✅ UpdateTemplateAsync_TemplateNotFound_ReturnsFailed
  ✅ ExportTemplateToJsonAsync_ValidId_ReturnsJsonString
  ✅ ExportTemplateToJsonAsync_NonExistentId_ReturnsFailed
  ✅ ImportTemplateFromJsonAsync_ValidTemplate_SavesToDb
  ✅ ImportTemplateFromJsonAsync_NullTemplate_ReturnsFailed
  ✅ WidgetDto_WithWidgetType_MapsToConcreteEntity
  ✅ ConcreteEntity_MapsToWidgetDto_WithWidgetType

Passed: 24
Skipped: 1
Failed: 0
```

---

## Test Dependencies & Mocks

### BFFControllerTests Mocks:
- `IBffService` (service under test)
- `Mock<HttpClient>` (mocked HTTP client)
- `Mock<IMapper>` (mocked AutoMapper)
- `Mock<ILogger<BffService>>` (mocked logger)
- `FigloConfiguration` (test configuration with BackendUrl)

### ReportTemplateServiceTests Mocks:
- `IReportTemplateRepository` (mocked - core dependency)
- `IMapper` (real instance using MappingProfile from Shared project)
- `ILogger<ReportTemplateService>` (mocked)

---

## Notes

- All tests use xUnit's `[Fact]` attribute for deterministic tests
- Tests use FluentResults `Result<T>` for explicit error handling
- BFF tests use mock HttpClient to avoid external dependencies
- ReportTemplate tests use real AutoMapper to verify DTO/entity conversions
- Repository is mocked to isolate service business logic
- All tests follow Arrange-Act-Assert (AAA) pattern
- Mock verification ensures repository methods are called correctly
- Both success and failure paths are tested for each feature

