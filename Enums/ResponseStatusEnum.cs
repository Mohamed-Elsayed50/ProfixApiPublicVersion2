namespace ProfixApi.Enums;

public enum ResponseStatusEnum
{
    Success = 200,
    Failure = 500,
    NotFound = 400,
    Unauthorized = 401,
    Exists = 800,
    validationError = 422
}
