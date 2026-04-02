namespace FintechWallet.Application.Models;

public class ApiResult<T>
{
    public bool Success { get; init; }
    public string Code { get; init; } = "ok";
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }

    public static ApiResult<T> Ok(T data, string message = "") => new()
    {
        Success = true,
        Data = data,
        Message = message,
        Code = "ok"
    };

    public static ApiResult<T> Fail(string code, string message) => new()
    {
        Success = false,
        Code = code,
        Message = message
    };
}
