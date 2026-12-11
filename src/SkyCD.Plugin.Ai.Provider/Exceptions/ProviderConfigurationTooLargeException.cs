namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class ProviderConfigurationTooLargeException() : AiProviderException("configuration exceeds 64 KiB");
