namespace foras_core_common;

public record Error(string Code, string Description, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);
    public static readonly Error NullValue = new("NullValue", "Value cannot be null", ErrorType.Failure);
    public static readonly Error AccessControlError = new("AccessControl", "Access denied", ErrorType.Authorization);
    public static readonly Error ExceptionError = new("InternalServerError", "An unexpected error occurred. Please try again later.", ErrorType.Failure);

    public static Error Failure(string code, string description) =>
        new(code, description, ErrorType.Failure);

    public static Error NotFound(string code, string description) =>
        new(code, description, ErrorType.NotFound);

    public static Error Validation(string code, string description) =>
        new(code, description, ErrorType.Validation);

    public static Error Conflict(string code, string description) =>
        new(code, description, ErrorType.Conflict);

    public static Error Parsing(string code, string description) =>
        new(code, description, ErrorType.Parsing);

    public bool IsValidation => Type == ErrorType.Validation;
    public bool IsNotFound => Type == ErrorType.NotFound;

    public static Error ConsolidateValidationMessages(string code, string heading, IEnumerable<Error> errors)
    {
        string[] errorDescriptions = errors
            .Where(e => e.Type == ErrorType.Validation)
            .Select(e => e.Description)
            .ToArray();
        string consolidatedDescriptions = string.Join(",\n", errorDescriptions);
        return Validation(code, $"{heading}: {consolidatedDescriptions}");
    }
}