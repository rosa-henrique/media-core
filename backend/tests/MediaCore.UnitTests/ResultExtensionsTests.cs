using MediaCore.Errors;

namespace MediaCore.UnitTests;

public sealed class ResultExtensionsTests
{
    [Fact]
    public void InferredValueAndImplicitErrorResolveToTheirRespectiveBranches()
    {
        Result<int> success = 42;
        var error = Error.Validation("test.invalid", "Invalid");
        Result<int> failure = error;

        Assert.Equal(42, success.Resolve(value => value, _ => -1));
        Assert.Equal(error, failure.Resolve(_ => default, errors => Assert.Single(errors)));
    }

    [Fact]
    public void InferredErrorListValueRemainsSuccess()
    {
        IReadOnlyList<Error> errors = [Error.Failure()];
        Result<IReadOnlyList<Error>> result = ResultValue.From(errors);
        Result<IReadOnlyList<Error>> implicitResult = errors;

        Assert.True(result.Resolve(_ => true, _ => false));
        Assert.True(implicitResult.Resolve(_ => false, _ => true));
    }

    [Fact]
    public void ErrorCanBeAnExplicitSuccessOrFailure()
    {
        var error = Error.Failure();
        Result<Error> success = ResultValue.From(error);
        var failure = Result<Error>.Failure(error);

        Assert.True(success.Resolve(_ => true, _ => false));
        Assert.True(failure.Resolve(_ => false, _ => true));
    }

    [Fact]
    public void ResolveInvokesSuccessHandlerWithValue()
    {
        var result = Result<int>.Success(42);

        int resolved = result.Resolve(
            value => value + 1,
            _ => -1);

        Assert.Equal(43, resolved);
    }

    [Fact]
    public void FailureWithSingleErrorInvokesFailureHandlerWithReadOnlyList()
    {
        var error = Error.Failure("test.failure", "Failure");
        var result = Result<int>.Failure(error);

        bool resolved = result.Resolve(
            _ => false,
            errors => errors.Count == 1 && errors[0] == error);

        Assert.True(resolved);
    }

    [Fact]
    public void FailureWithListCopiesErrorsBeforeStoringThem()
    {
        var firstError = Error.Failure("test.first", "First");
        var secondError = Error.Failure("test.second", "Second");
        List<Error> errors = [firstError];
        var result = Result<int>.Failure(errors);

        errors.Add(secondError);

        bool resolved = result.Resolve(
            _ => false,
            storedErrors => storedErrors.Count == 1 && storedErrors[0] == firstError);

        Assert.True(resolved);
    }

    [Fact]
    public void FailureWithEmptyListInvokesFailureHandler()
    {
        var result = Result<int>.Failure(Array.Empty<Error>());

        bool resolved = result.Resolve(
            _ => false,
            errors => errors.Count == 0);

        Assert.True(resolved);
    }

    [Fact]
    public void ResolveDistinguishesSuccessListFromFailureList()
    {
        IReadOnlyList<Error> value = [Error.Failure("test.value", "Value")];
        var success = Result<IReadOnlyList<Error>>.Success(value);
        var failure = Result<IReadOnlyList<Error>>.Failure(Error.Failure());

        Assert.True(success.Resolve(_ => true, _ => false));
        Assert.True(failure.Resolve(_ => false, _ => true));
    }

    [Fact]
    public void ResolveThrowsWhenEitherHandlerIsNull()
    {
        var result = Result<int>.Success(42);

        Assert.Throws<ArgumentNullException>(() =>
            result.Resolve(null!, _ => 0));
        Assert.Throws<ArgumentNullException>(() =>
            result.Resolve(_ => 0, null!));
    }
}
