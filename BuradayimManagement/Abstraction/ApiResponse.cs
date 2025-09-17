using System.Net;
namespace BuradayimManagement;

public class APIResponse
{
    public bool IsSuccess { get; set; }
    public List<Error> Errors { get; set; } = [];

    public static implicit operator APIResponse(Result request)
    {
        return new APIResponse
        {
            IsSuccess = request.IsSuccess,
			Errors = request.Errors,
        };
    }
	public static APIResponse Failure(HttpStatusCode code = HttpStatusCode.BadRequest,
		params Error[] errors)
	{
		return new APIResponse
		{
			IsSuccess = false,
			Errors = [..errors],
			Code = code
		};
	}
	public static APIResponse Success(HttpStatusCode code = HttpStatusCode.OK)
	{
		return new APIResponse
		{
			IsSuccess = true,
			Errors = [],
			Code = code
		};
	}
	public HttpStatusCode Code { get; set; }

}

public class APIResponse<T> : APIResponse
{
    public T? Data { get; set; }

    public static implicit operator APIResponse<T>(Result<T> request)
    {
        return new APIResponse<T>
        {
            IsSuccess = request.IsSuccess,
            Errors = request.Errors,
            Data = request.Data,
        };
    }
	public new static APIResponse<T> Failure(HttpStatusCode code = HttpStatusCode.BadRequest,
		params Error[] errors)
	{
		return new APIResponse<T>
		{
			IsSuccess = false,
			Errors = [.. errors],
			Code = code
		};
	}
	public new static APIResponse<T> Success(T TObject, HttpStatusCode code = HttpStatusCode.OK)
	{
		return new APIResponse<T>
		{
			IsSuccess = true,
			Data = TObject,
			Code = code
		};
	}
}

public class PaginatedApiResponse<T> : APIResponse<T>
{
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public List<T> Items { get; set; } = [];

    public new static PaginatedApiResponse<T> Failure(HttpStatusCode code = HttpStatusCode.BadRequest,
        params Error[] errors)
    {
        return new PaginatedApiResponse<T>
        {
            IsSuccess = false,
            Errors = [.. errors],
            TotalCount = 0,
            PageNumber = 0,
            PageSize = 0,
            Code = code
        };
    }

    public static implicit operator PaginatedApiResponse<T>(PaginatedResult<T> request)
    {
        return new PaginatedApiResponse<T>
        {
            IsSuccess = request.IsSuccess,
            Errors = request.Errors,
            Items = request.Data,
            TotalCount = request.TotalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            Code = request.IsSuccess ? HttpStatusCode.OK : HttpStatusCode.BadRequest
        };
    }
}
