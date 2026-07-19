namespace MyMedia.Rcl.ApiClient.Services.Core;

public sealed class ApiResponse<T>
{
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public int? StatusCode { get; set; }

    public bool Success => string.IsNullOrWhiteSpace(ErrorMessage);

    public static ApiResponse<T> Ok(T? data, int? statusCode = 200) => new() { Data = data, StatusCode = statusCode };
    public static ApiResponse<T> Fail(string message, int? statusCode = null) => new() { ErrorMessage = message, StatusCode = statusCode };
}
