using System;

namespace SkyCD.Plugin.Ai.Provider.Exceptions;

public abstract class AiProviderException(string reason) : InvalidOperationException($"AI provider unavailable: {reason}");
