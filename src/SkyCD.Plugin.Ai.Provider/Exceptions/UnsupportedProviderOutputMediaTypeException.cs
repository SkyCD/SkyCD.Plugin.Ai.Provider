namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class UnsupportedProviderOutputMediaTypeException() : AiProviderException("the configured provider exposes plain text through the shared API");
