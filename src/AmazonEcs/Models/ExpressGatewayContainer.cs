using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ExpressGatewayContainer
{
    /// <summary>
    /// The image used to start a container. This string is passed directly to the Docker daemon. Images in the Docker Hub registry are available by default. Other repositories are specified with either repository-url/image:tag or repository-url/image@digest. For Express services, the image typically contains a web application that listens on the specified container port. The image can be stored in Amazon ECR, Docker Hub, or any other container registry accessible to your execution role.
    /// </summary>
    [JsonPropertyName("image")]
    public required string Image
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port number on the container that receives traffic from the load balancer. Default is 80.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerPort")]
    public int? ContainerPort { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsLogsConfiguration")]
    public ExpressGatewayServiceAwsLogsConfiguration? AwsLogsConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryCredentials")]
    public ExpressGatewayRepositoryCredentials? RepositoryCredentials { get; init; }

    /// <summary>
    /// The command that is passed to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("command")]
    public IReadOnlyList<string>? Command { get; init; }

    /// <summary>
    /// The environment variables to pass to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environment")]
    public IReadOnlyList<KeyValuePairModel>? Environment { get; init; }

    /// <summary>
    /// The secrets to pass to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secrets")]
    public IReadOnlyList<Secret>? Secrets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExpressGatewayContainer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Image.ValueEquals(other.Image)
            && ContainerPort.ValueEquals(other.ContainerPort)
            && AwsLogsConfiguration.ValueEquals(other.AwsLogsConfiguration)
            && RepositoryCredentials.ValueEquals(other.RepositoryCredentials)
            && Command.ValueEquals(other.Command)
            && Environment.ValueEquals(other.Environment)
            && Secrets.ValueEquals(other.Secrets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Image);
        hash.AddValue(ContainerPort);
        hash.AddValue(AwsLogsConfiguration);
        hash.AddValue(RepositoryCredentials);
        hash.AddValue(Command);
        hash.AddValue(Environment);
        hash.AddValue(Secrets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
