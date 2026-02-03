using Figlo.Shared.Models;
using Microsoft.Azure.Cosmos;
using System.Text.Json;

namespace backend.repositories
{
    public class CosmosDbRepository : IReportTemplateRepository
    {
        private readonly CosmosClient _cosmosClient;
        private readonly ILogger<CosmosDbRepository> _logger;
        private Container _container;
        private const string DatabaseId = "figlo-new-reporting";
        private const string ContainerId = "Templates";

        public CosmosDbRepository(CosmosClient cosmosClient, ILogger<CosmosDbRepository> logger)
        {
            _cosmosClient = cosmosClient;
            _logger = logger;
            InitializeContainer();
        }

        private void InitializeContainer()
        {
            try
            {
                var database = _cosmosClient.GetDatabase(DatabaseId);
                _container = database.GetContainer(ContainerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing Cosmos DB container");
                throw;
            }
        }

        public async Task<Template?> AddTemplateAsync(Template template)
        {
            try
            {
                if (template.Id == Guid.Empty)
                {
                    template.Id = Guid.NewGuid();
                }

                var response = await _container.CreateItemAsync(
                    template,
                    new PartitionKey(template.Id.ToString())
                );

                _logger.LogInformation("Template created in Cosmos DB: {TemplateId}", template.Id);
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                _logger.LogWarning("Template already exists: {TemplateId}", template.Id);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving template to Cosmos DB");
                return null;
            }
        }

        public async Task<Template?> GetTemplateByIdAsync(Guid id)
        {
            try
            {
                var response = await _container.ReadItemAsync<Template>(
                    id.ToString(),
                    new PartitionKey(id.ToString())
                );

                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogInformation("Template not found: {TemplateId}", id);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching template by id: {TemplateId}", id);
                return null;
            }
        }

        public async Task<Template?> GetTemplateByNameAsync(string name)
        {
            try
            {
                var query = new QueryDefinition(
                    "SELECT * FROM c WHERE c.name = @name"
                ).WithParameter("@name", name);

                var iterator = _container.GetItemQueryIterator<Template>(query);
                var results = await iterator.ReadNextAsync();

                return results.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching template by name: {TemplateName}", name);
                return null;
            }
        }

        public async Task<List<Template>> GetAllTemplatesAsync()
        {
            try
            {
                var query = new QueryDefinition("SELECT * FROM c");
                var iterator = _container.GetItemQueryIterator<Template>(query);
                var templates = new List<Template>();

                while (iterator.HasMoreResults)
                {
                    var results = await iterator.ReadNextAsync();
                    templates.AddRange(results);
                }

                return templates;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all templates");
                return new List<Template>();
            }
        }

        public async Task<bool> DeleteTemplateAsync(Guid id)
        {
            try
            {
                await _container.DeleteItemAsync<Template>(
                    id.ToString(),
                    new PartitionKey(id.ToString())
                );

                _logger.LogInformation("Template deleted from Cosmos DB: {TemplateId}", id);
                return true;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Template not found for deletion: {TemplateId}", id);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting template with id: {TemplateId}", id);
                return false;
            }
        }

        public async Task<Template?> UpdateTemplateAsync(Template template)
        {
            try
            {
                var response = await _container.ReplaceItemAsync(
                    template,
                    template.Id.ToString(),
                    new PartitionKey(template.Id.ToString())
                );

                _logger.LogInformation("Template updated in Cosmos DB: {TemplateId}", template.Id);
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Template not found for update: {TemplateId}", template.Id);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating template with id: {TemplateId}", template.Id);
                return null;
            }
        }

        internal Container GetContainer()
        {
            return _container;
        }
    }
}
