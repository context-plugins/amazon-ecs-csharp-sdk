using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The update status of the capacity provider. The following are the possible states that is returned. DELETE_IN_PROGRESS The capacity provider is in the process of being deleted. DELETE_COMPLETE The capacity provider was successfully deleted and has an INACTIVE status. DELETE_FAILED The capacity provider can't be deleted. The update status reason provides further details about why the delete failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateStatus>))]
public sealed class UpdateStatus : OpenStringEnum<UpdateStatus>
{
    private UpdateStatus(string value) : base(value)
    {
    }

    public static readonly UpdateStatus CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly UpdateStatus CreateComplete = new("CREATE_COMPLETE");

    public static readonly UpdateStatus CreateFailed = new("CREATE_FAILED");

    public static readonly UpdateStatus DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly UpdateStatus DeleteComplete = new("DELETE_COMPLETE");

    public static readonly UpdateStatus DeleteFailed = new("DELETE_FAILED");

    public static readonly UpdateStatus UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly UpdateStatus UpdateComplete = new("UPDATE_COMPLETE");

    public static readonly UpdateStatus UpdateFailed = new("UPDATE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDeleteFailed,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateComplete,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateComplete => onUpdateComplete(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateComplete,
        Action onCreateFailed,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action onDeleteFailed,
        Action onUpdateInProgress,
        Action onUpdateComplete,
        Action onUpdateFailed,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateComplete) onUpdateComplete();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
