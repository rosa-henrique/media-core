namespace MediaCore.Errors;

public readonly record struct Error
{
    private Error(string code, string description, ErrorType type, IDictionary<string, object>? metadata)
    {
        Code = code;
        Description = description;
        Type = type;
        NumericType = (int)type;
        Metadata = metadata;
    }

    public string Code { get; }
    public string Description { get; }
    public ErrorType Type { get; }
    public int NumericType { get; }
    public IDictionary<string, object>? Metadata { get; }

    public static Error Failure(
        string code = "Error.Failure",
        string description = "Ocorreu uma falha",
        IDictionary<string, object>? metadata = null) =>
        new(code, description, ErrorType.Failure, metadata);

    public static Error Validation(
        string code = "Error.Validation",
        string description = "Ocorreu um erro de validação",
        IDictionary<string, object>? metadata = null) =>
        new(code, description, ErrorType.Validation, metadata);
}
