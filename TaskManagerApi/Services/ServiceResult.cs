namespace TaskManagerApi.Services;

public enum ResultStatus
{
    Success,
    NotFound,
    Forbidden,
    BadRequest,
    Unauthorized
}

public class ServiceResult
{
    public ResultStatus Status { get; init; }
    public string? Error { get; init; }
    public bool IsSuccess => Status == ResultStatus.Success;

    public static ServiceResult Ok() => new() { Status = ResultStatus.Success };

    public static ServiceResult Fail(ResultStatus status, string error) =>
        new() { Status = status, Error = error };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; init; }

    public static ServiceResult<T> Ok(T data) =>
        new() { Status = ResultStatus.Success, Data = data };

    public static new ServiceResult<T> Fail(ResultStatus status, string error) =>
        new() { Status = status, Error = error };
}