namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class InvalidHttpsPortException() : AiProviderException("port 80 is not used with https");
