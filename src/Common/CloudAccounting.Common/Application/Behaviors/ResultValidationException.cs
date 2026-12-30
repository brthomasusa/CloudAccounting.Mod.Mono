using CloudAccounting.Common.Domain;
using FluentValidation.Results;
using Wolverine.FluentValidation;

namespace CloudAccounting.Common.Application.Behaviors;

public sealed class ResultValidationException : Exception
{
    public ValidationError ValidationError { get; }

    public ResultValidationException(ValidationError validationError)
        : base(validationError.Description)
    {
        ValidationError = validationError;
    }
}

public sealed class ResultFailureAction<T> : IFailureAction<T>
{
    public void Throw(T message, IReadOnlyList<ValidationFailure> failures)
    {
        Error[] errors = failures
            .Select(f => Error.Problem(f.PropertyName, f.ErrorMessage))
            .ToArray();

        throw new ResultValidationException(new ValidationError(errors));
    }
}
