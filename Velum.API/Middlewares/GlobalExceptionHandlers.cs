using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Functions.Errors;

namespace Velum.Middlewares;
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(
            exception,
            "Ocorreu uma exceção não tratada. TraceId: {TraceId}",
            httpContext.TraceIdentifier
        );

        var (statusCode, title) = exception switch
        {
            EmailAlreadyExists => (HttpStatusCode.Conflict, "Email ja cadastrado"),
            UserNotFound => (HttpStatusCode.NotFound, "Usuario não encontrado"),
            RefreshTokenIsInvalid => (HttpStatusCode.BadRequest, "Token is invalid"),
            UserDontHavePermision => (HttpStatusCode.Unauthorized, "Você não tem permissão para fazer isso"),
            RoleInvalid => (HttpStatusCode.BadRequest, "Role is invalid"),
            CredentialsAreInvalid => (HttpStatusCode.Unauthorized, "Credentials are invalid"),
            
            _ => (HttpStatusCode.InternalServerError, "Erro interno do servidor")
        };
        
        httpContext.Response.StatusCode = (int)statusCode;

        var problemDetails = new ProblemDetails()
        {
            Status = (int)statusCode,
            Title = title,
            Detail = exception.Message
        };
        
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
