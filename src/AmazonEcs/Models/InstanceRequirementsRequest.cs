using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record InstanceRequirementsRequest
{
    [JsonPropertyName("vCpuCount")]
    public required VCpuCountRangeRequest VCpuCount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("memoryMiB")]
    public required MemoryMiBRequest MemoryMiB
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CPU manufacturers to include or exclude. You can specify intel, amd, or amazon-web-services to control which CPU types are used for your workloads.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpuManufacturers")]
    public IReadOnlyList<CpuManufacturer>? CpuManufacturers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryGiBPerVCpu")]
    public MemoryGiBPerVCpuRequest? MemoryGiBPerVCpu { get; init; }

    /// <summary>
    /// The instance types to exclude from selection. Use this to prevent Amazon ECS from selecting specific instance types that may not be suitable for your workloads.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludedInstanceTypes")]
    public IReadOnlyList<string>? ExcludedInstanceTypes { get; init; }

    /// <summary>
    /// The instance generations to include. You can specify current to use the latest generation instances, or previous to include previous generation instances for cost optimization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceGenerations")]
    public IReadOnlyList<InstanceGeneration>? InstanceGenerations { get; init; }

    /// <summary>
    /// The maximum price for Spot instances as a percentage over the lowest priced On-Demand instance. This helps control Spot instance costs while maintaining access to capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spotMaxPricePercentageOverLowestPrice")]
    public int? SpotMaxPricePercentageOverLowestPrice { get; init; }

    /// <summary>
    /// The price protection threshold for On-Demand Instances, as a percentage higher than an identified On-Demand price. The identified On-Demand price is the price of the lowest priced current generation C, M, or R instance type with your specified attributes. If no current generation C, M, or R instance type matches your attributes, then the identified price is from either the lowest priced current generation instance types or, failing that, the lowest priced previous generation instance types that match your attributes. When Amazon ECS selects instance types with your attributes, we will exclude
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onDemandMaxPricePercentageOverLowestPrice")]
    public int? OnDemandMaxPricePercentageOverLowestPrice { get; init; }

    /// <summary>
    /// Indicates whether to include bare metal instance types. Set to included to allow bare metal instances, excluded to exclude them, or required to use only bare metal instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bareMetal")]
    public BareMetal? BareMetal { get; init; }

    /// <summary>
    /// Indicates whether to include burstable performance instance types (T2, T3, T3a, T4g). Set to included to allow burstable instances, excluded to exclude them, or required to use only burstable instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("burstablePerformance")]
    public BurstablePerformance? BurstablePerformance { get; init; }

    /// <summary>
    /// Indicates whether the instance types must support hibernation. When set to true, only instance types that support hibernation are selected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requireHibernateSupport")]
    public bool? RequireHibernateSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkInterfaceCount")]
    public NetworkInterfaceCountRequest? NetworkInterfaceCount { get; init; }

    /// <summary>
    /// Indicates whether to include instance types with local storage. Set to included to allow local storage, excluded to exclude it, or required to use only instances with local storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localStorage")]
    public LocalStorage? LocalStorage { get; init; }

    /// <summary>
    /// The local storage types to include. You can specify hdd for hard disk drives, ssd for solid state drives, or both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localStorageTypes")]
    public IReadOnlyList<LocalStorageType>? LocalStorageTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalLocalStorageGB")]
    public TotalLocalStorageGbRequest? TotalLocalStorageGb { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baselineEbsBandwidthMbps")]
    public BaselineEbsBandwidthMbpsRequest? BaselineEbsBandwidthMbps { get; init; }

    /// <summary>
    /// The accelerator types to include. You can specify gpu for graphics processing units, fpga for field programmable gate arrays, or inference for machine learning inference accelerators.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceleratorTypes")]
    public IReadOnlyList<AcceleratorType>? AcceleratorTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceleratorCount")]
    public AcceleratorCountRequest? AcceleratorCount { get; init; }

    /// <summary>
    /// The accelerator manufacturers to include. You can specify nvidia, amd, amazon-web-services, or xilinx depending on your accelerator requirements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceleratorManufacturers")]
    public IReadOnlyList<AcceleratorManufacturer>? AcceleratorManufacturers { get; init; }

    /// <summary>
    /// The specific accelerator names to include. For example, you can specify a100, v100, k80, or other specific accelerator models.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceleratorNames")]
    public IReadOnlyList<AcceleratorName>? AcceleratorNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceleratorTotalMemoryMiB")]
    public AcceleratorTotalMemoryMiBRequest? AcceleratorTotalMemoryMiB { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkBandwidthGbps")]
    public NetworkBandwidthGbpsRequest? NetworkBandwidthGbps { get; init; }

    /// <summary>
    /// The instance types to include in the selection. When specified, Amazon ECS only considers these instance types, subject to the other requirements specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedInstanceTypes")]
    public IReadOnlyList<string>? AllowedInstanceTypes { get; init; }

    /// <summary>
    /// The maximum price for Spot instances as a percentage of the optimal On-Demand price. This provides more precise cost control for Spot instance selection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxSpotPriceAsPercentageOfOptimalOnDemandPrice")]
    public int? MaxSpotPriceAsPercentageOfOptimalOnDemandPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceRequirementsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VCpuCount.ValueEquals(other.VCpuCount)
            && MemoryMiB.ValueEquals(other.MemoryMiB)
            && CpuManufacturers.ValueEquals(other.CpuManufacturers)
            && MemoryGiBPerVCpu.ValueEquals(other.MemoryGiBPerVCpu)
            && ExcludedInstanceTypes.ValueEquals(other.ExcludedInstanceTypes)
            && InstanceGenerations.ValueEquals(other.InstanceGenerations)
            && SpotMaxPricePercentageOverLowestPrice.ValueEquals(other.SpotMaxPricePercentageOverLowestPrice)
            && OnDemandMaxPricePercentageOverLowestPrice.ValueEquals(other.OnDemandMaxPricePercentageOverLowestPrice)
            && BareMetal.ValueEquals(other.BareMetal)
            && BurstablePerformance.ValueEquals(other.BurstablePerformance)
            && RequireHibernateSupport.ValueEquals(other.RequireHibernateSupport)
            && NetworkInterfaceCount.ValueEquals(other.NetworkInterfaceCount)
            && LocalStorage.ValueEquals(other.LocalStorage)
            && LocalStorageTypes.ValueEquals(other.LocalStorageTypes)
            && TotalLocalStorageGb.ValueEquals(other.TotalLocalStorageGb)
            && BaselineEbsBandwidthMbps.ValueEquals(other.BaselineEbsBandwidthMbps)
            && AcceleratorTypes.ValueEquals(other.AcceleratorTypes)
            && AcceleratorCount.ValueEquals(other.AcceleratorCount)
            && AcceleratorManufacturers.ValueEquals(other.AcceleratorManufacturers)
            && AcceleratorNames.ValueEquals(other.AcceleratorNames)
            && AcceleratorTotalMemoryMiB.ValueEquals(other.AcceleratorTotalMemoryMiB)
            && NetworkBandwidthGbps.ValueEquals(other.NetworkBandwidthGbps)
            && AllowedInstanceTypes.ValueEquals(other.AllowedInstanceTypes)
            && MaxSpotPriceAsPercentageOfOptimalOnDemandPrice.ValueEquals(
                other.MaxSpotPriceAsPercentageOfOptimalOnDemandPrice)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VCpuCount);
        hash.AddValue(MemoryMiB);
        hash.AddValue(CpuManufacturers);
        hash.AddValue(MemoryGiBPerVCpu);
        hash.AddValue(ExcludedInstanceTypes);
        hash.AddValue(InstanceGenerations);
        hash.AddValue(SpotMaxPricePercentageOverLowestPrice);
        hash.AddValue(OnDemandMaxPricePercentageOverLowestPrice);
        hash.AddValue(BareMetal);
        hash.AddValue(BurstablePerformance);
        hash.AddValue(RequireHibernateSupport);
        hash.AddValue(NetworkInterfaceCount);
        hash.AddValue(LocalStorage);
        hash.AddValue(LocalStorageTypes);
        hash.AddValue(TotalLocalStorageGb);
        hash.AddValue(BaselineEbsBandwidthMbps);
        hash.AddValue(AcceleratorTypes);
        hash.AddValue(AcceleratorCount);
        hash.AddValue(AcceleratorManufacturers);
        hash.AddValue(AcceleratorNames);
        hash.AddValue(AcceleratorTotalMemoryMiB);
        hash.AddValue(NetworkBandwidthGbps);
        hash.AddValue(AllowedInstanceTypes);
        hash.AddValue(MaxSpotPriceAsPercentageOfOptimalOnDemandPrice);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
