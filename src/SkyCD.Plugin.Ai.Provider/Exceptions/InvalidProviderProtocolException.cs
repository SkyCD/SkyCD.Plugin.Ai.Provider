namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public sealed class InvalidProviderProtocolException() : AiProviderException("the protocol must be http or https");
