
namespace Api_Bi.Dtos;

public record ApiResponse<T>(bool status, string? message, T? data)
{
    public static ApiResponse<T> Ok(T data, string? message = null) => new(true, message, data);
    public static ApiResponse<T> Fail(string message) => new(false, message, default);
}

public record Result<T>(bool Success, string? Message, T? Data)
{
    public static Result<T> Ok(T data, string? msg = null) => new(true, msg, data);
    public static Result<T> Fail(string msg) => new(false, msg, default);
}
public static class ApiResponse
{
    public static ApiResponse<T> Ok<T>(T data, string? message = null) => new(true, message, data);
    public static ApiResponse<T> Fail<T>(string message) => new(false, message, default);
}