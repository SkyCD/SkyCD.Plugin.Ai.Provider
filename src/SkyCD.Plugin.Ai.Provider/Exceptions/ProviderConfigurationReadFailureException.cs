namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class ProviderConfigurationReadFailureException(string exceptionType) : AiProviderException($"configuration cannot be read: {exceptionType}");
