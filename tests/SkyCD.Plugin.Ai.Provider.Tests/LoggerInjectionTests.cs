using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Logging;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Ai.Provider.Exceptions;
using SkyCD.Plugin.Ai.Provider.Models;
using SkyCD.Plugin.Ai.Provider.Sources;
using SkyCD.TestSupport;
using Xunit;

namespace SkyCD.Plugin.Ai.Provider.Tests;

public sealed class LoggerInjectionTests
{
    [Fact]
    public async Task ClientUsesTheConstructorLoggerForRequestOutcomes()
    {
        var logger = new RecordingLogger();
        var client = new AiProviderClient(new HttpClient(new StubHandler(HttpStatusCode.OK,
            """{"choices":[{"message":{"content":"ok"}}]}""")), logger);

        await client.GenerateAsync(Settings(), Context(), CancellationToken.None);

        Assert.Contains("Sending an AI provider request.", logger.Messages);
        Assert.Contains("Received an AI provider response.", logger.Messages);
    }

    [Fact]
    public async Task ClientUsesTheConstructorLoggerForHttpFailures()
    {
        var logger = new RecordingLogger();
        var client = new AiProviderClient(new HttpClient(new StubHandler(HttpStatusCode.InternalServerError,
            """{"error":{"message":"boom"}}""")), logger);

        await Assert.ThrowsAsync<AiProviderException>(() =>
            client.GenerateAsync(Settings(), Context(), CancellationToken.None));

        Assert.Contains(logger.Messages, message => message.Contains("HTTP 500"));
    }

    [Fact]
    public async Task PluginForwardsTheHostLoggerToTheClient()
    {
        using var workspace = new TestWorkspace();
        var plugin = new AiProviderPlugin(Path.Combine(workspace.Root, "provider.json"),
            new HttpClient(new StubHandler(HttpStatusCode.OK, """{"choices":[{"message":{"content":"ok"}}]}""")));
        plugin.SaveSettings(new AiProviderSettings { Enabled = true });
        var host = new RecordingLogger();

        plugin.InitializeLogger(host);
        await plugin.GenerateAsync(Context(), CancellationToken.None);

        Assert.Contains("Sending an AI provider request.", host.Messages);
        Assert.Contains("Received an AI provider response.", host.Messages);
    }

    [Fact]
    public void ForwardingLoggerDefersToTheHostLoggerArrivingLater()
    {
        var forwarding = new ForwardingPluginLogger();
        Assert.False(forwarding.IsEnabled(PluginLogLevel.Debug));

        var host = new RecordingLogger();
        forwarding.Initialize(host);
        forwarding.Log(PluginLogLevel.Debug, "forwarded");

        Assert.True(forwarding.IsEnabled(PluginLogLevel.Debug));
        Assert.Equal(PluginLogLevel.Trace, forwarding.MinimumLevel);
        Assert.Equal(["forwarded"], host.Messages);
    }

    private static AiProviderSettings Settings() => new()
    {
        Enabled = true,
        ApiKey = "secret",
        Model = "gpt-4o-mini"
    };

    private static DescriptionContext Context() =>
        new("entry", "source", "context", new DescriptionContextOptions(),
            [new DescriptionContextPart("filename", "text/plain", "holiday.jpg")]);

    private sealed class RecordingLogger : IPluginLogger
    {
        public List<string> Messages { get; } = [];

        public PluginLogLevel MinimumLevel => PluginLogLevel.Trace;

        public bool IsEnabled(PluginLogLevel level) => true;

        public void Log(PluginLogLevel level, string message) => Messages.Add(message);
    }

    private sealed class StubHandler(HttpStatusCode status, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });
    }
}
