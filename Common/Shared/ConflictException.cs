namespace Common.Shared;

public sealed class ConflictException(string message) : Exception(message);

public sealed class PersistenceException(string message, Exception inner) : Exception(message, inner);

public sealed class FeatureUnavailableException(string message) : Exception(message);
