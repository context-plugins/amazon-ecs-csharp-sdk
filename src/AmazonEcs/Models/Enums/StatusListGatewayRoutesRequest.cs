using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListGatewayRoutesRequest>))]
public sealed class StatusListGatewayRoutesRequest : OpenStringEnum<StatusListGatewayRoutesRequest>
{
    private StatusListGatewayRoutesRequest(string value) : base(value)
    {
    }

    public static readonly StatusListGatewayRoutesRequest Active = new("ACTIVE");

    public static readonly StatusListGatewayRoutesRequest CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StatusListGatewayRoutesRequest CreateFailed = new("CREATE_FAILED");

    public static readonly StatusListGatewayRoutesRequest UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly StatusListGatewayRoutesRequest UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusListGatewayRoutesRequest DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StatusListGatewayRoutesRequest DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCreateInProgress,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCreateInProgress,
        Action onCreateFailed,
        Action onUpdateInProgress,
        Action onUpdateFailed,
        Action onDeleteInProgress,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
