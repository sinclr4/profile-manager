using Microsoft.Azure.Cosmos;
using ProfileEditor.Contracts.Models;
using System.Net;
using UserModel = ProfileEditor.Contracts.Models.User;

namespace ProfileEditor.Api.Data;

/// <summary>
/// User repository implementation using Cosmos DB
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly Container _container;

    public UserRepository(CosmosClient cosmosClient, IConfiguration configuration)
    {
        var databaseName = configuration["CosmosDb:DatabaseName"] ?? "ProfileEditor";
        var containerName = "users";
        
        _container = cosmosClient.GetContainer(databaseName, containerName);
    }

    public async Task<UserModel?> GetAsync(string userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _container.ReadItemAsync<UserModel>(
                userId, 
                new PartitionKey(userId), 
                cancellationToken: cancellationToken);
            
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<UserModel?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition(
            "SELECT * FROM c WHERE c.email = @email")
            .WithParameter("@email", email);

        using var iterator = _container.GetItemQueryIterator<UserModel>(query);
        
        if (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(cancellationToken);
            return response.FirstOrDefault();
        }

        return null;
    }

    public async Task<UserModel> CreateAsync(UserModel user, CancellationToken cancellationToken = default)
    {
        var response = await _container.CreateItemAsync(
            user, 
            new PartitionKey(user.UserId), 
            cancellationToken: cancellationToken);
        
        return response.Resource;
    }

    public async Task<UserModel> UpdateAsync(UserModel user, CancellationToken cancellationToken = default)
    {
        var response = await _container.ReplaceItemAsync(
            user, 
            user.Id, 
            new PartitionKey(user.UserId),
            new ItemRequestOptions { IfMatchEtag = user.ETag },
            cancellationToken: cancellationToken);
        
        return response.Resource;
    }

    public async Task DeleteAsync(string userId, CancellationToken cancellationToken = default)
    {
        await _container.DeleteItemAsync<UserModel>(
            userId, 
            new PartitionKey(userId), 
            cancellationToken: cancellationToken);
    }
}

/// <summary>
/// Reference data repository implementation using Cosmos DB
/// </summary>
public class ReferenceDataRepository : IReferenceDataRepository
{
    private readonly Container _container;

    public ReferenceDataRepository(CosmosClient cosmosClient, IConfiguration configuration)
    {
        var databaseName = configuration["CosmosDb:DatabaseName"] ?? "ProfileEditor";
        var containerName = "reference-data";
        
        _container = cosmosClient.GetContainer(databaseName, containerName);
    }

    public async Task<List<ServiceCatalogueEntry>> GetServicesAsync(CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition(
            "SELECT * FROM c WHERE c.type = @type")
            .WithParameter("@type", ReferenceDataTypes.Service);

        var results = new List<ServiceCatalogueEntry>();
        using var iterator = _container.GetItemQueryIterator<ServiceCatalogueEntry>(query);

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(cancellationToken);
            results.AddRange(response);
        }

        return results;
    }

    public async Task<ServiceCatalogueEntry?> GetServiceAsync(string code, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _container.ReadItemAsync<ServiceCatalogueEntry>(
                code, 
                new PartitionKey(ReferenceDataTypes.Service), 
                cancellationToken: cancellationToken);
            
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<List<FacilityCatalogueEntry>> GetFacilitiesAsync(CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition(
            "SELECT * FROM c WHERE c.type = @type")
            .WithParameter("@type", ReferenceDataTypes.Facility);

        var results = new List<FacilityCatalogueEntry>();
        using var iterator = _container.GetItemQueryIterator<FacilityCatalogueEntry>(query);

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(cancellationToken);
            results.AddRange(response);
        }

        return results;
    }

    public async Task<List<OrganisationTypeCatalogueEntry>> GetOrganisationTypesAsync(CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition(
            "SELECT * FROM c WHERE c.type = @type")
            .WithParameter("@type", ReferenceDataTypes.OrganisationType);

        var results = new List<OrganisationTypeCatalogueEntry>();
        using var iterator = _container.GetItemQueryIterator<OrganisationTypeCatalogueEntry>(query);

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(cancellationToken);
            results.AddRange(response);
        }

        return results;
    }

    public async Task<ServiceCatalogueEntry> CreateServiceAsync(ServiceCatalogueEntry service, CancellationToken cancellationToken = default)
    {
        var response = await _container.CreateItemAsync(
            service, 
            new PartitionKey(ReferenceDataTypes.Service), 
            cancellationToken: cancellationToken);
        
        return response.Resource;
    }

    public async Task<ServiceCatalogueEntry> UpdateServiceAsync(ServiceCatalogueEntry service, CancellationToken cancellationToken = default)
    {
        var response = await _container.ReplaceItemAsync(
            service, 
            service.Id, 
            new PartitionKey(ReferenceDataTypes.Service),
            cancellationToken: cancellationToken);
        
        return response.Resource;
    }

    public async Task DeleteServiceAsync(string code, CancellationToken cancellationToken = default)
    {
        await _container.DeleteItemAsync<ServiceCatalogueEntry>(
            code, 
            new PartitionKey(ReferenceDataTypes.Service), 
            cancellationToken: cancellationToken);
    }
}
