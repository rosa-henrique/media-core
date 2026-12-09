using System.Diagnostics.CodeAnalysis;

namespace MediaCore.Errors;

public static class ResultExtensions
{
    extension<TValue>(Result<TValue>)
    {
        [SuppressMessage(
            "Design",
            "CA1000:Do not declare static members on generic types",
            Justification = "This static extension member intentionally adds a factory to Result<TValue>.")]
        public static Result<TValue> Success(TValue value) =>
            new(new ResultValue<TValue>(value));

        [SuppressMessage(
            "Design",
            "CA1000:Do not declare static members on generic types",
            Justification = "This static extension member intentionally adds a factory to Result<TValue>.")]
        public static Result<TValue> Failure(Error error) =>
            new(Array.AsReadOnly([error]));

        [SuppressMessage(
            "Design",
            "CA1000:Do not declare static members on generic types",
            Justification = "This static extension member intentionally adds a factory to Result<TValue>.")]
        public static Result<TValue> Failure(IReadOnlyList<Error> errors)
        {
            ArgumentNullException.ThrowIfNull(errors);

            return new(Array.AsReadOnly([.. errors]));
        }
    }

    extension<TValue>(Result<TValue> result)
    {
        public TResult Resolve<TResult>(
            Func<TValue, TResult> onSuccess,
            Func<IReadOnlyList<Error>, TResult> onFailure)
        {
            ArgumentNullException.ThrowIfNull(onSuccess);
            ArgumentNullException.ThrowIfNull(onFailure);

            return result switch
            {
                ResultValue<TValue> success => onSuccess(success.Value),
                IReadOnlyList<Error> errors => onFailure(errors),
            };
        }
    }
}
