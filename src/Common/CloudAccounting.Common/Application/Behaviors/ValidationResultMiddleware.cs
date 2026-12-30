using CloudAccounting.Common.Domain;

namespace CloudAccounting.Common.Application.Behaviors;

public static class ValidationResultMiddleware
{
    public static Result OnException(ResultValidationException ex)
        => Result.Failure(ex.ValidationError);

    public static Result<T> OnException<T>(ResultValidationException ex)
        => Result.Failure<T>(ex.ValidationError);
}
