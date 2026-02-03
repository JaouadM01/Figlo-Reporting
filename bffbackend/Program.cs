using Bffbackend.Services; // make ReportService visible to Program.cs
using Figlo_Connections_Manager;
using Figlo_Connections_Manager.Extensions;
using Figlo.Shared.Mappings;
using Figlo.Shared.models.Configuration;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

FigloConfiguration figloConfiguration = new();
builder.Configuration.Bind("Figlo", figloConfiguration);
builder.Services.AddSingleton(figloConfiguration);

// CORS: allow local frontend during development
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "LocalDevPolicy",
        policy =>
        {
            policy
                .WithOrigins(figloConfiguration.FrontendUrl)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    );
});

// Figlo connection
var version = "29.0";
var serverUrl = $"https://dev-11-web03.figlo-nl.local/FigloPlatform/{version}/";

builder.Services.AddConnectionManager(
    new Figlo_Connections_Manager_Settings
    {
        UseSessionCaching = true,
        BusinessUrl = $"{serverUrl}/Figlo.Hawanedo.Business.WebService/Business.asmx",
        BusinessNLDUrl = $"{serverUrl}/Figlo.Hawanedo.Business.WebService/Business.NLD.asmx",
        HDNMessageServiceUrl =
            $"{serverUrl}/BerichtenManagerService_deploy/Webservices/HDNMessageService.svc",
        PortalProviderServiceUrl =
            $"{serverUrl}/Figlo.Studio.Webservice/PortalProviderService.asmx",
        SurveyServiceUrl = $"{serverUrl}/Figlo.Survey.service/surveyservice.asmx",
        UserName = "ps.manager",
        Password = "Figlo@2018",
        SendTimeoutOverride = new TimeSpan(0, 2, 0),
    }
);

IronPdf.Installation.LinuxAndDockerDependenciesAutoConfig = false;
IronPdf.Installation.ChromeGpuMode = IronPdf.Engines.Chrome.ChromeGpuModes.Disabled;

// Fix for crashes in Docker image for .NET 8
IronPdf.Installation.SingleProcess = true;

// AutoMapper registration (MappingProfile in backend project)
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Register typed http client for ReportService (ReportService must be resolvable by DI)
builder.Services.AddHttpClient<BffService>();

// Register cleanup hosted service to remove old generated PDFs (retention default: 120 minutes)
builder.Services.AddHostedService<GeneratedPdfsCleanupService>();

builder.Services.AddScoped<IBffService, BffService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BFF API", Version = "v1" });
});

var app = builder.Build();

// Log welke environment wordt gebruikt
if (app.Environment.IsDevelopment())
{
    app.Logger.LogInformation("✅ Development environment - Backend on localhost:5161");
    app.UseDeveloperExceptionPage();
}
else
{
    app.Logger.LogInformation("✅ Production environment - Backend on localhost:5162");
}

// Enable Swagger in both Development and Production (voor testing)
app.UseSwagger();
app.UseSwaggerUI();

// Use CORS policy for development frontend
app.UseCors("LocalDevPolicy");
app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.Run();
