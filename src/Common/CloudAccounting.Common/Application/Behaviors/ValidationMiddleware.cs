using CloudAccounting.Common.Domain;
using FluentValidation;
using FluentValidation.Results;
using Wolverine;
using Wolverine.Runtime.Handlers;

namespace CloudAccounting.Common.Application.Behaviors;

public static class ValidationMiddleware
{
    public static async Task<(HandlerContinuation, object?)> BeforeAsync<T>(
        T message,
        IEnumerable<IValidator<T>> validators,
        HandlerChain chain,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return (HandlerContinuation.Continue, null);
        }

        var context = new ValidationContext<T>(message);

        ValidationResult[] validationResults = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        ValidationFailure[] failures = validationResults
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .ToArray();

        if (failures.Length == 0)
        {
            return (HandlerContinuation.Continue, null);
        }

        Error[] errors = failures
            .Select(f => Error.Problem(f.ErrorCode, f.ErrorMessage))
            .ToArray();

        var validationError = new ValidationError(errors);

        object failureResult = CreateFailureResult(chain, validationError);

        return (HandlerContinuation.Stop, failureResult);
    }

    private static object CreateFailureResult(HandlerChain chain, ValidationError validationError)
    {
        // Unwrap Task<TResponse> or ValueTask<TResponse> to get Result or Result<TValue>
        Type returnType = chain.Handlers[0].Method.ReturnType;

        if (returnType.IsGenericType &&
            (returnType.GetGenericTypeDefinition() == typeof(Task<>) ||
             returnType.GetGenericTypeDefinition() == typeof(ValueTask<>)))
        {
            returnType = returnType.GetGenericArguments()[0];
        }

        // If the handler returns Result<TValue>, invoke new Result<TValue>(default, false, validationError)
        if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            return Activator.CreateInstance(returnType, null, false, validationError)!;
        }

        // Otherwise return non-generic Result.Failure(validationError)
        return Result.Failure(validationError);
    }
}
