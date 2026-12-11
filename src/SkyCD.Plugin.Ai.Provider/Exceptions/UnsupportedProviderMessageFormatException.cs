namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class UnsupportedProviderMessageFormatException() : AiProviderException("the provider returned an unsupported message format");
