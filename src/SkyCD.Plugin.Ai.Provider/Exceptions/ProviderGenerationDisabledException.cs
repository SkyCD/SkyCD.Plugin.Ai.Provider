namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class ProviderGenerationDisabledException() : AiProviderException("generation is disabled; configure and save the AI provider in Options");
