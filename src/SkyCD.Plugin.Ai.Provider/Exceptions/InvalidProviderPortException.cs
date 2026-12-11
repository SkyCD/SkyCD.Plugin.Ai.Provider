namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class InvalidProviderPortException() : AiProviderException("the port must be between 1 and 65535");
