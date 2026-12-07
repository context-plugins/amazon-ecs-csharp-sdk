using System.Net.Http;
using AmazonEcs.Api;
using AmazonEcs.Core;
using AmazonEcs.Core.Configuration;
using AmazonEcs.Core.Logging;
using AmazonEcs.Core.Models;

namespace AmazonEcs;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon EC2 Container Service. 3 operation(s).
/// </summary>
public sealed class AmazonEcsClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonEcsClient(HttpClient httpClient, AmazonEcsClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonEcsClient/2014-11-13 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2014-11-13"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_ECS_LOG"),
            "AmazonEcsClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AccountSetting AccountSetting => field ??= new AccountSetting(_rawClient, _server, _auth);

    public AmazonEcsAmazonElasticContainerServiceEcsApi AmazonEcsAmazonElasticContainerServiceEcsApi =>
        field ??= new AmazonEcsAmazonElasticContainerServiceEcsApi(_rawClient, _server, _auth);

    public AttributeApi AttributeApi => field ??= new AttributeApi(_rawClient, _server, _auth);

    public CapacityProviders CapacityProviders => field ??= new CapacityProviders(_rawClient, _server, _auth);

    public Clusters Clusters => field ??= new Clusters(_rawClient, _server, _auth);

    public ContainerInstances ContainerInstances => field ??= new ContainerInstances(_rawClient, _server, _auth);

    public Daemon Daemon => field ??= new Daemon(_rawClient, _server, _auth);

    public DaemonTaskDefinitionApi DaemonTaskDefinitionApi =>
        field ??= new DaemonTaskDefinitionApi(_rawClient, _server, _auth);

    public ExpressGatewayService ExpressGatewayService =>
        field ??= new ExpressGatewayService(_rawClient, _server, _auth);

    public GatewayApi GatewayApi => field ??= new GatewayApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public ServiceDeploymentApi ServiceDeploymentApi => field ??= new ServiceDeploymentApi(_rawClient, _server, _auth);

    public TaskDefinitions TaskDefinitions => field ??= new TaskDefinitions(_rawClient, _server, _auth);

    public TaskSetApi TaskSetApi => field ??= new TaskSetApi(_rawClient, _server, _auth);

    public Tasks Tasks => field ??= new Tasks(_rawClient, _server, _auth);
}
