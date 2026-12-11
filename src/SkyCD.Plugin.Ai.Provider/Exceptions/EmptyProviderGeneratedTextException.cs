namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class EmptyProviderGeneratedTextException() : AiProviderException("the provider returned empty generated text");
