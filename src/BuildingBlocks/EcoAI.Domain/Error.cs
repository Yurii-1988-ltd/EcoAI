

namespace EcoAI.Domain;

public sealed record Error
{
    public string Code { get;  }
    public string Description { get;  }
    public ErrorType Type { get;  }

    public Error(string code, string description, ErrorType errorType)
    {
        Code = code;
        Description = description;
        Type = errorType;
    }
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);
    public static readonly Error NullValue= new("General.Null",
        "Null value was provided",
        ErrorType.Failure);

    public static Error Failure(string code, string description)
        => new(code, description, ErrorType.Failure);
    public static Error NotFound(string code, string description)
        => new(code, description, ErrorType.NotFound);
    public static Error Problem(string code, string description)
        => new(code, description, ErrorType.Problem);
    public static Error Conflict(string code, string description)
        => new(code, description, ErrorType.Conflict);
    public static Error Validation(
       string code,
       string description)
       => new(code, description, ErrorType.Validation);
    public static Error EmptyGuid()
     => new(
         "General.EmptyGuid",
         "Guid cannot be empty.",
         ErrorType.Validation);

}
