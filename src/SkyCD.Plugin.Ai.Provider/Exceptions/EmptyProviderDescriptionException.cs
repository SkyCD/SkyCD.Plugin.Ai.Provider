namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class EmptyProviderDescriptionException() : AiProviderException("the provider returned an empty description");
