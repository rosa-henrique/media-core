namespace MediaCore.Errors;

public readonly union Result<TValue>(ResultValue<TValue>, IReadOnlyList<Error>)
{
};
