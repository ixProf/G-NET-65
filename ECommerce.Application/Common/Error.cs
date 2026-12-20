using System.Text.Json.Serialization;

namespace ECommerce.Application.Common;

public sealed record Error(string Code, string Description, ErrorType ErrorType)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    public static Error Failure(
        string code = "General.Failure",
        string description = "A general failure has occurred")
        => new(code, description, ErrorType.Failure);

    public static Error Validation(
        string code = "General.Validation",
        string description = "Validation failed")
        => new(code, description, ErrorType.Validation);

    public static Error NotFound(
        string code = "General.NotFound",
        string description = "Resource not found")
        => new(code, description, ErrorType.NotFound);

    public static Error Conflict(
        string code = "General.Conflict",
        string description = "Conflict Occured")
        => new(code, description, ErrorType.Conflict);

    public static Error Forbidden(
        string code = "General.Forbidden",
        string description = "Forbidden")
        => new(code, description, ErrorType.Forbidden);

    public static Error Unauthorized(
        string code = "General.Unauthorized",
        string description = "UnAuthorized")
        => new(code, description, ErrorType.Unauthorized);

    public static Error InvalidCredentials(
        string code = "General.InvalidCredentials",
        string description = "Invalid credentials")
        => new(code, description, ErrorType.InvalidCredentials);
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Forbidden = 5,
    InvalidCredentials = 6
}