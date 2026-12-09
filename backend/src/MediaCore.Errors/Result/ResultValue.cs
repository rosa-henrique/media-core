namespace MediaCore.Errors;

public readonly record struct ResultValue<TValue>(TValue Value);
