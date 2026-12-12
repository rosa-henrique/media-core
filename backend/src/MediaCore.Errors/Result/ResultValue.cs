namespace MediaCore.Errors;

public readonly record struct ResultValue<TValue>(TValue Value);

public static class ResultValue
{
    public static ResultValue<TValue> From<TValue>(TValue value) => new(value);
}
