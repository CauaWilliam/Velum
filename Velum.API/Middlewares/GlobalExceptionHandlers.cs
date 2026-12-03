using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Functions.Errors;
using Velum.Infra.Functions.Errors;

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

        if (exception is ValidationException validationException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            var validationProblemDetails = new HttpValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Erro de validação",
                Detail = "Ocorreram um ou mais erros de validação."
            };

            await httpContext.Response.WriteAsJsonAsync(validationProblemDetails, cancellationToken);
            return true;
        }

        var (statusCode, title) = exception switch
        {
            EmailAlreadyExists => (HttpStatusCode.Conflict, "Email ja cadastrado"),
            UserNotFound => (HttpStatusCode.NotFound, "Usuario não encontrado"),
            PatientNotFound => (HttpStatusCode.NotFound, "Paciente não encontrado"),
            MedicationNotFound => (HttpStatusCode.NotFound, "Medicação não encontrada"),
            RefreshTokenIsInvalid => (HttpStatusCode.BadRequest, "Token is invalid"),
            UserDontHavePermission => (HttpStatusCode.Forbidden, "Você não tem permissão para fazer isso"),
            RoleInvalid => (HttpStatusCode.BadRequest, "Role is invalid"),
            CredentialsAreInvalid => (HttpStatusCode.Unauthorized, "Credentials are invalid"),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Não autorizado"),
            InvalidOperationException => (HttpStatusCode.BadRequest, "Operação inválida"),
            InfraRefreshTokenIsInvalid => (HttpStatusCode.BadRequest, "Token is invalid"),
            CommitmentNotFound => (HttpStatusCode.NotFound, "Commitment not found"),
            Exception ex when ex.Message.Contains("Cuidador ja associado") => (HttpStatusCode.Conflict, "Cuidador já associado"),
            Exception ex when ex.Message.Contains("não pertence a você") => (HttpStatusCode.Forbidden, "Você não tem permissão para fazer isso"),
            
            _ => (HttpStatusCode.InternalServerError, "Erro interno do servidor")
        };
        
        httpContext.Response.StatusCode = (int)statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = exception.Message
        };
        
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
