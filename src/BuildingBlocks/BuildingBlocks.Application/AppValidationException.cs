namespace BuildingBlocks.Application;

public sealed class AppValidationException(string message) : Exception(message);
