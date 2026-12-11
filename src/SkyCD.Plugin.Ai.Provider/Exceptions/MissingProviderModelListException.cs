namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class MissingProviderModelListException() : AiProviderException("the provider did not return a model list");
