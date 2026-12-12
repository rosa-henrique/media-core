namespace MediaCore.Errors;

public readonly union Result<TValue>(ResultValue<TValue>, IReadOnlyList<Error>)
{
    public static implicit operator Result<TValue>(TValue value) =>
        new(new ResultValue<TValue>(value));

    public static implicit operator Result<TValue>(Error error) =>
        new(Array.AsReadOnly([error]));
}
