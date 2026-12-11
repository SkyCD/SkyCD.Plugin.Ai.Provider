namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class MissingProviderMessageContentException() : AiProviderException("the provider response has no message content");
