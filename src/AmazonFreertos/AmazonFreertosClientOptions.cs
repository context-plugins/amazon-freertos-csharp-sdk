using System;
using System.Collections.Generic;
using AmazonFreertos.Core.Authentication;
using AmazonFreertos.Core.Configuration;
using AmazonFreertos.Core.Hooks;
using AmazonFreertos.Servers;

namespace AmazonFreertos;

public class AmazonFreertosClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = new();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to <c>System.Threading.Timeout.InfiniteTimeSpan</c> to wait
    /// indefinitely.
    /// </summary>
    public TimeSpan StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// AWS Signature Version 4
    /// </summary>
    public string? AwsSigV4 { get; set; }
    public CredentialProvider<string>? AwsSigV4Provider { get; set; }
}
