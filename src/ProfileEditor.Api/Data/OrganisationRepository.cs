using Microsoft.Azure.Cosmos;
using ProfileEditor.Contracts.Models;
using System.Net;

namespace ProfileEditor.Api.Data;

/// <summary>
/// Organisation repository implementation using Cosmos DB
/// </summary>
public class OrganisationRepository : IOrganisationRepository
{
    private readonly Container _container;

    public OrganisationRepository(CosmosClient cosmosClient, IConfiguration configuration)
    {
        var databaseName = configuration["CosmosDb:DatabaseName"] ?? "ProfileEditor";
        var containerName = "organisations";
        
        _container = cosmosClient.GetContainer(databaseName, containerName);
    }

    public async Task<OrganisationProfile?> GetAsync(string odsCode, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _container.ReadItemAsync<OrganisationProfile>(
                odsCode, 
                new PartitionKey(odsCode), 
                cancellationToken: cancellationToken);
            
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<List<OrganisationProfile>> ListAsync(List<string> odsCodes, CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition(
            "SELECT * FROM c WHERE ARRAY_CONTAINS(@odsCodes, c.odsCode)")
            .WithParameter("@odsCodes", odsCodes);

        var results = new List<OrganisationProfile>();
        using var iterator = _container.GetItemQueryIterator<OrganisationProfile>(query);

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(cancellationToken);
            results.AddRange(response);
        }

        return results;
    }

    public async Task<OrganisationProfile> CreateAsync(OrganisationProfile profile, CancellationToken cancellationToken = default)
    {
        var response = await _container.CreateItemAsync(
            profile, 
            new PartitionKey(profile.OdsCode), 
            cancellationToken: cancellationToken);
        
        return response.Resource;
    }

    public async Task<OrganisationProfile> UpdateAsync(OrganisationProfile profile, CancellationToken cancellationToken = default)
    {
        var response = await _container.ReplaceItemAsync(
            profile, 
            profile.Id, 
            new PartitionKey(profile.OdsCode),
            new ItemRequestOptions { IfMatchEtag = profile.ETag },
            cancellationToken: cancellationToken);
        
        return response.Resource;
    }

    public async Task DeleteAsync(string odsCode, CancellationToken cancellationToken = default)
    {
        await _container.DeleteItemAsync<OrganisationProfile>(
            odsCode, 
            new PartitionKey(odsCode), 
            cancellationToken: cancellationToken);
    }

    public async Task<List<OrganisationProfile>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var queryDefinition = new QueryDefinition(
            "SELECT * FROM c WHERE CONTAINS(LOWER(c.organisationName), @query) OR CONTAINS(LOWER(c.odsCode), @query)")
            .WithParameter("@query", query.ToLowerInvariant());

        var results = new List<OrganisationProfile>();
        using var iterator = _container.GetItemQueryIterator<OrganisationProfile>(queryDefinition);

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(cancellationToken);
            results.AddRange(response);
        }

        return results;
    }
}
