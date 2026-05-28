using FluentValidation;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Domain.Exceptions;
using System.Text.Json;

namespace Pedidos.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Falha de validação.");
            var errors = ex.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            await WriteResponseAsync(context, StatusCodes.Status400BadRequest, new
            {
                message = "Erro de validação.",
                errors
            });
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Recurso não encontrado.");
            await WriteResponseAsync(context, StatusCodes.Status404NotFound, new
            {
                message = ex.Message
            });
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Regra de negócio violada.");
            await WriteResponseAsync(context, StatusCodes.Status400BadRequest, new
            {
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado.");
            await WriteResponseAsync(context, StatusCodes.Status500InternalServerError, new
            {
                message = "Ocorreu um erro inesperado."
            });
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, int statusCode, object payload)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
