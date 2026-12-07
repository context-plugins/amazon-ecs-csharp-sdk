using AmazonEcs.Core;
using AmazonEcs.Core.Authentication;
using AmazonEcs.Core.Authentication.ApiKey;

namespace AmazonEcs;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonEcsClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_ECS_SIGV4"));
    }
}
