using System.Net.Http;
using AmazonFreertos.Api;
using AmazonFreertos.Core;
using AmazonFreertos.Core.Configuration;
using AmazonFreertos.Core.Logging;
using AmazonFreertos.Core.Models;

namespace AmazonFreertos;

/// <summary>
/// The Amazon FreeRTOS Management API provides programmatic access to manage FreeRTOS software configurations, OTA updates, and device connectivity for microcontroller-based IoT devices.
/// </summary>
public sealed class AmazonFreertosClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonFreertosClient(HttpClient httpClient, AmazonFreertosClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonFreertosClient/2021-11-29 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2021-11-29"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_FREERTOS_LOG"),
            "AmazonFreertosClient",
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

    /// <summary>
    /// Over-the-air firmware update management
    /// </summary>
    public OtaUpdates OtaUpdates => field ??= new OtaUpdates(_rawClient, _server, _auth);

    /// <summary>
    /// FreeRTOS software configuration management
    /// </summary>
    public SoftwareConfigurations SoftwareConfigurations =>
        field ??= new SoftwareConfigurations(_rawClient, _server, _auth);

    /// <summary>
    /// Resource metadata labels
    /// </summary>
    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
