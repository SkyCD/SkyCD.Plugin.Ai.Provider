using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Ai.Provider.Exceptions;
using SkyCD.Plugin.Ai.Provider.Models;
using SkyCD.SDK.Capabilities.AiText;
using SkyCD.TestSupport;
using Xunit;

namespace SkyCD.Plugin.Ai.Provider.Tests;

/// <summary>Issue #2563: provider failures surface a machine-readable reason for the Translation test.</summary>
public sealed class ProviderTextFailureMappingTests
{
    [Theory]
    [InlineData("the selected text-generation model is no longer configured", AiTextFailureKind.TargetUnavailable)]
    [InlineData("the provider request timed out", AiTextFailureKind.TimedOut)]
    [InlineData("the provider returned empty generated text", AiTextFailureKind.EmptyResult)]
    [InlineData("the provider returned an empty description", AiTextFailureKind.EmptyResult)]
    [InlineData("the provider could not be reached (No such host is known.)", AiTextFailureKind.NetworkUnreachable)]
    [InlineData("the provider returned 401 Unauthorized", AiTextFailureKind.AuthenticationRequired)]
    [InlineData("the provider returned 403 Forbidden: bad key", AiTextFailureKind.RequestRejected)]
    [InlineData("the provider returned 429 Too Many Requests", AiTextFailureKind.RateLimited)]
    [InlineData("the provider returned 400 Bad Request", AiTextFailureKind.RequestRejected)]
    [InlineData("the provider returned 500 Internal Server Error", AiTextFailureKind.Unknown)]
    [InlineData("the provider returned junk", AiTextFailureKind.Unknown)]
    [InlineData("something entirely different", AiTextFailureKind.Unknown)]
    public void ProviderErrorsMapToFailureKinds(string message, AiTextFailureKind kind)
    {
        var cause = new TestAiProviderException(message);
        var failure = ProviderTextFailures.FromProviderError(cause);

        Assert.Equal(kind, failure.Kind);
        Assert.Same(cause, failure.InnerException);
    }

    [Fact]
    public async Task StaleTargetReportsUnavailable()
    {
        using var workspace = new TestWorkspace();
        var preset = AiProviderCatalog.Find("ollama")!;
        var plugin = new AiProviderPlugin(Path.Combine(workspace.Root, "provider.json"));
        plugin.SaveSettings(new AiProviderSettings
        {
            ProviderId = "ollama",
            Protocol = "http",
            Address = preset.Address,
            Port = preset.Port,
            Model = "test-model",
            Enabled = true
        });

        var exception = await Assert.ThrowsAsync<AiTextGenerationException>(() =>
            plugin.GenerateTextAsync(new AiTextRequest("stale", "Translate.", "Hello"), CancellationToken.None));

        Assert.Equal(AiTextFailureKind.TargetUnavailable, exception.Kind);
    }
}

file sealed class TestAiProviderException(string reason) : AiProviderException(reason);
