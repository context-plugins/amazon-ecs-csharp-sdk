using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DaemonContainerDefinition
{
    /// <summary>
    /// The name of the container. Up to 255 letters (uppercase and lowercase), numbers, underscores, and hyphens are allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The image used to start the container. This string is passed directly to the Docker daemon. Images in the Docker Hub registry are available by default. Other repositories are specified with either repository-url/image:tag or repository-url/image@digest .
    /// </summary>
    [JsonPropertyName("image")]
    public required string Image
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount (in MiB) of memory to present to the container. If the container attempts to exceed the memory specified here, the container is killed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public int? Memory { get; init; }

    /// <summary>
    /// The soft limit (in MiB) of memory to reserve for the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryReservation")]
    public int? MemoryReservation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryCredentials")]
    public RepositoryCredentials? RepositoryCredentials { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthCheck")]
    public HealthCheck? HealthCheck { get; init; }

    /// <summary>
    /// The number of cpu units reserved for the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpu")]
    public int? Cpu { get; init; }

    /// <summary>
    /// If the essential parameter of a container is marked as true, and that container fails or stops for any reason, all other containers that are part of the task are stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("essential")]
    public bool? Essential { get; init; }

    /// <summary>
    /// The entry point that's passed to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entryPoint")]
    public IReadOnlyList<string>? EntryPoint { get; init; }

    /// <summary>
    /// The command that's passed to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("command")]
    public IReadOnlyList<string>? Command { get; init; }

    /// <summary>
    /// The working directory to run commands inside the container in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workingDirectory")]
    public string? WorkingDirectory { get; init; }

    /// <summary>
    /// A list of files containing the environment variables to pass to a container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentFiles")]
    public IReadOnlyList<EnvironmentFile>? EnvironmentFiles { get; init; }

    /// <summary>
    /// The environment variables to pass to a container.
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

    /// <summary>
    /// When this parameter is true, the container is given read-only access to its root file system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readonlyRootFilesystem")]
    public bool? ReadonlyRootFilesystem { get; init; }

    /// <summary>
    /// The mount points for data volumes in your container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mountPoints")]
    public IReadOnlyList<MountPoint>? MountPoints { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logConfiguration")]
    public LogConfiguration? LogConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firelensConfiguration")]
    public FirelensConfiguration? FirelensConfiguration { get; init; }

    /// <summary>
    /// When this parameter is true, the container is given elevated privileges on the host container instance (similar to the root user).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privileged")]
    public bool? Privileged { get; init; }

    /// <summary>
    /// The user to use inside the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }

    /// <summary>
    /// A list of ulimits to set in the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ulimits")]
    public IReadOnlyList<Ulimit>? Ulimits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linuxParameters")]
    public DaemonLinuxParameters? LinuxParameters { get; init; }

    /// <summary>
    /// The dependencies defined for container startup and shutdown. A container can contain multiple dependencies on other containers in a task definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dependsOn")]
    public IReadOnlyList<ContainerDependency>? DependsOn { get; init; }

    /// <summary>
    /// Time duration (in seconds) to wait before giving up on resolving dependencies for a container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTimeout")]
    public int? StartTimeout { get; init; }

    /// <summary>
    /// Time duration (in seconds) to wait before the container is forcefully killed if it doesn't exit normally on its own.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stopTimeout")]
    public int? StopTimeout { get; init; }

    /// <summary>
    /// A list of namespaced kernel parameters to set in the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("systemControls")]
    public IReadOnlyList<SystemControl>? SystemControls { get; init; }

    /// <summary>
    /// When this parameter is true, you can deploy containerized applications that require stdin or a tty to be allocated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interactive")]
    public bool? Interactive { get; init; }

    /// <summary>
    /// When this parameter is true, a TTY is allocated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pseudoTerminal")]
    public bool? PseudoTerminal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("restartPolicy")]
    public ContainerRestartPolicy? RestartPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonContainerDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Image.ValueEquals(other.Image)
            && Memory.ValueEquals(other.Memory)
            && MemoryReservation.ValueEquals(other.MemoryReservation)
            && RepositoryCredentials.ValueEquals(other.RepositoryCredentials)
            && HealthCheck.ValueEquals(other.HealthCheck)
            && Cpu.ValueEquals(other.Cpu)
            && Essential.ValueEquals(other.Essential)
            && EntryPoint.ValueEquals(other.EntryPoint)
            && Command.ValueEquals(other.Command)
            && WorkingDirectory.ValueEquals(other.WorkingDirectory)
            && EnvironmentFiles.ValueEquals(other.EnvironmentFiles)
            && Environment.ValueEquals(other.Environment)
            && Secrets.ValueEquals(other.Secrets)
            && ReadonlyRootFilesystem.ValueEquals(other.ReadonlyRootFilesystem)
            && MountPoints.ValueEquals(other.MountPoints)
            && LogConfiguration.ValueEquals(other.LogConfiguration)
            && FirelensConfiguration.ValueEquals(other.FirelensConfiguration)
            && Privileged.ValueEquals(other.Privileged)
            && User.ValueEquals(other.User)
            && Ulimits.ValueEquals(other.Ulimits)
            && LinuxParameters.ValueEquals(other.LinuxParameters)
            && DependsOn.ValueEquals(other.DependsOn)
            && StartTimeout.ValueEquals(other.StartTimeout)
            && StopTimeout.ValueEquals(other.StopTimeout)
            && SystemControls.ValueEquals(other.SystemControls)
            && Interactive.ValueEquals(other.Interactive)
            && PseudoTerminal.ValueEquals(other.PseudoTerminal)
            && RestartPolicy.ValueEquals(other.RestartPolicy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Image);
        hash.AddValue(Memory);
        hash.AddValue(MemoryReservation);
        hash.AddValue(RepositoryCredentials);
        hash.AddValue(HealthCheck);
        hash.AddValue(Cpu);
        hash.AddValue(Essential);
        hash.AddValue(EntryPoint);
        hash.AddValue(Command);
        hash.AddValue(WorkingDirectory);
        hash.AddValue(EnvironmentFiles);
        hash.AddValue(Environment);
        hash.AddValue(Secrets);
        hash.AddValue(ReadonlyRootFilesystem);
        hash.AddValue(MountPoints);
        hash.AddValue(LogConfiguration);
        hash.AddValue(FirelensConfiguration);
        hash.AddValue(Privileged);
        hash.AddValue(User);
        hash.AddValue(Ulimits);
        hash.AddValue(LinuxParameters);
        hash.AddValue(DependsOn);
        hash.AddValue(StartTimeout);
        hash.AddValue(StopTimeout);
        hash.AddValue(SystemControls);
        hash.AddValue(Interactive);
        hash.AddValue(PseudoTerminal);
        hash.AddValue(RestartPolicy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
