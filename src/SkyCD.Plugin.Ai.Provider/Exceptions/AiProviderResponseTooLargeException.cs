namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class AiProviderResponseTooLargeException() : AiProviderException("the provider response exceeded the size limit");
