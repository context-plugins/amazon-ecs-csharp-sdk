using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ListServiceDeploymentsRequest
{
    /// <summary>
    /// The ARN or name of the service
    /// </summary>
    [JsonPropertyName("service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The cluster that hosts the service. This can either be the cluster name or ARN. Starting April 15, 2023, Amazon Web Services will not onboard new customers to Amazon Elastic Inference (EI), and will help current customers migrate their workloads to options that offer better price and performance. If you don't specify a cluster, default is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cluster")]
    public string? Cluster { get; init; }

    /// <summary>
    /// An optional filter you can use to narrow the results. If you do not specify a status, then all status values are included in the result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public IReadOnlyList<StatusListServiceDeploymentsRequest>? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public CreatedAt? CreatedAt { get; init; }

    /// <summary>
    /// The nextToken value returned from a ListServiceDeployments request indicating that more results are available to fulfill the request and further calls are needed. If you provided maxResults, it's possible the number of results is fewer than maxResults.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of service deployment results that ListServiceDeployments returned in paginated output. When this parameter is used, ListServiceDeployments only returns maxResults results in a single page along with a nextToken response element. The remaining results of the initial request can be seen by sending another ListServiceDeployments request with the returned nextToken value. This value can be between 1 and 100. If this parameter isn't used, then ListServiceDeployments returns up to 20 results and a nextToken value if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListServiceDeploymentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Service.ValueEquals(other.Service)
            && Cluster.ValueEquals(other.Cluster)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && NextToken.ValueEquals(other.NextToken)
            && MaxResults.ValueEquals(other.MaxResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Service);
        hash.AddValue(Cluster);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(NextToken);
        hash.AddValue(MaxResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
