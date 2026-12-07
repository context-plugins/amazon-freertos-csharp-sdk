using AmazonFreertos.Core;
using AmazonFreertos.Core.Authentication;
using AmazonFreertos.Core.Authentication.ApiKey;

namespace AmazonFreertos;

internal sealed class AuthSchemes
{
    public IAuthScheme AwsSigV4 { get; }

    public AuthSchemes(AmazonFreertosClientOptions options)
    {
        AwsSigV4 =
            ApiKeyHeaderScheme.Create(
                "AwsSigV4",
                "Authorization",
                options.AwsSigV4Provider,
                options.AwsSigV4 ?? EnvironmentVariables.Get("AMAZON_FREERTOS_AWS_SIG_V4"));
    }
}
