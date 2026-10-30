namespace Velum.Application.Functions.Errors;

public sealed class EmailAlreadyExists() : Exception($"Este email ja existe.");
