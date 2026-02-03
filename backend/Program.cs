using Azure.Identity;
using backend.Configuration;
using backend.database;
using backend.services;
using Figlo.Shared.Mappings;
using Figlo.Shared.models.Configuration;
using Microsoft.Azure.Cosmos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

FigloConfiguration figloConfiguration = new();
builder.Configuration.Bind("Figlo", figloConfiguration);
builder.Services.AddSingleton(figloConfiguration);

// Voeg CORS toe
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowAngularFrontend",
        policy =>
        {
            var frontendUrl = figloConfiguration.FrontendUrl ?? "http://localhost:4200";
            policy
                .WithOrigins(frontendUrl) // Pas aan indien frontend op andere poort draait
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    );
});

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
});

// voeg AutoMapper toe
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// Configureer database en repository op basis van environment
if (builder.Environment.IsDevelopment())
{
    // Development: SQLite + SQLite repository
    builder.Services.AddDbContext<AppDbContext>(options =>
        options
            .UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
            .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
    );

    builder.Services.AddScoped<
        backend.repositories.IReportTemplateRepository,
        backend.repositories.ReportTemplateRepository
    >();
}
else
{
    // Production: Cosmos DB + Cosmos DB repository
    var cosmosConfig = new CosmosDbConfiguration();
    builder.Configuration.GetSection("CosmosDb").Bind(cosmosConfig);

    // Validate Cosmos configuration
    if (string.IsNullOrEmpty(cosmosConfig.Url) || cosmosConfig.Url.Contains("your-"))
    {
        throw new InvalidOperationException(
            "Cosmos DB is not properly configured in appsettings.Production.json. "
                + "Please set valid values for CosmosDb:Url and CosmosDb:ManagedIdentityClientId"
        );
    }

    // Register CosmosClient
    builder.Services.AddSingleton(sp =>
    {
        return new CosmosClient(
            accountEndpoint: cosmosConfig.Url,
            tokenCredential: new DefaultAzureCredential(
                new DefaultAzureCredentialOptions
                {
                    ManagedIdentityClientId = cosmosConfig.ManagedIdentityClientId,
                }
            ),
            new CosmosClientOptions
            {
                SerializerOptions = new CosmosSerializationOptions
                {
                    PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase,
                },
            }
        );
    });

    builder.Services.AddScoped<
        backend.repositories.IReportTemplateRepository,
        backend.repositories.CosmosDbRepository
    >();
}

builder.Services.AddScoped<ITemplateService, ReportTemplateService>();

var app = builder.Build();

// Log welke database wordt gebruikt
if (app.Environment.IsDevelopment())
{
    app.Logger.LogInformation("✅ Development environment - Using SQLite");
}
else
{
    app.Logger.LogInformation("✅ Production environment - Using Cosmos DB");
}

// Configure the HTTP request pipeline
// Enable Swagger in both Development and Production (voor testing)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
});

// Gebruik CORS policy
app.UseCors("AllowAngularFrontend");

// Disable HTTPS redirect voor lokale development
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

// Apply any pending EF Core migrations at startup (Development only)
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var db = services.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
            app.Logger.LogInformation("✅ Database migrations applied successfully.");
        }
        catch (Exception ex)
        {
            app.Logger.LogError(ex, "❌ An error occurred while migrating the database.");
            throw;
        }
    }
}

app.Run();
