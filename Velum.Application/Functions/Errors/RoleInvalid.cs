namespace Velum.Application.Functions.Errors;

public class RoleInvalid(string role) : Exception($"Esse cargo {role}, não existe"); 