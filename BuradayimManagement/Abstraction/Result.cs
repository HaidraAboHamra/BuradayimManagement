using Microsoft.AspNetCore.Mvc;

namespace BuradayimManagement;

public class Result
{
    public List<Error> Errors { get; set; } = [];
	public bool IsSuccess => !Errors.Any();
	public bool IsFailure => !IsSuccess;
	public int? StatusCode { get; set; } = null;
	public static Result Success()
	{
		return new Result();
	}
	public static Result Failure(Error error)
	{
		return (Result)error;
	}
	public static implicit operator Result(Error error)
	{
		return new Result()
		{
			Errors = [error],
			StatusCode = error.Code
		};
	}
	public static implicit operator ActionResult(Result result)
	{
		if (result.StatusCode is null or 0)
		{
			if (result.IsFailure)
			{
				return new ObjectResult(result)
				{
					StatusCode = 400,
				};
			}
			else
			{
				return new OkObjectResult(result);
			}
		}
		else
		{
			return new ObjectResult(result)
			{
				StatusCode = result.StatusCode,
			};
		}
	}

	public static implicit operator Result(List<Error> errors)
	{
		return new Result()
		{
			Errors = [..errors],
		};
	}

}

public class Result<T> : Result
{
    public T? Data { get; set; }
	public static Result<T> Failure(Error error)
	{
		return (Result<T>)error;
	}
	public static Result<T> Success(T TObject)
	{
		return new Result<T>()
		{
			Data = TObject
		};
	}
	public static implicit operator Result<T>(T TObject)
	{
		return new Result<T>()
		{
			Data = TObject,
		};
	}
	public static implicit operator Result<T>(Error error)
	{
		return new Result<T>()
		{
			Errors = [error],
			StatusCode = error.Code
		};
	}
	public static implicit operator Result<T>(List<Error> errors)
	{
		return new Result<T>()
		{
			Errors = [.. errors],
		};
	}
	public static implicit operator ActionResult(Result<T> TResult)
	{
		if (TResult.StatusCode is null or 0)
		{
			if (TResult.Data is null)
			{
				return new ObjectResult(TResult)
				{
					StatusCode = 404,
				};
			}
			if (TResult.IsFailure)
			{
				return new ObjectResult(TResult)
				{
					StatusCode = 400,
				};

			}
			else
			{
				return new OkObjectResult(TResult);
			}
		}
		else
		{
			if (TResult.IsSuccess)
			{
				if (TResult.Data is not null)
				{
					return new ObjectResult(TResult)
					{
						StatusCode = TResult.StatusCode,
						Value = TResult.Data
					};
				}
				else
				{
					return new ObjectResult(TResult)
					{
						StatusCode = TResult.StatusCode,
					};
				}
				
			}
			else
			{
				return new ObjectResult(TResult)
				{
					StatusCode = TResult.StatusCode,
				};
			}
		}
	}

}

public class PaginatedResult<T> : Result<List<T>>
{
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }

	public static PaginatedResult<T> Failure(Error error)
	{
		return (PaginatedResult<T>)error;
	}
	public static implicit operator PaginatedResult<T>(Error error)
	{
		return new PaginatedResult<T>()
		{
			Errors = [error],
			StatusCode = error.Code
		};
	}
	public static implicit operator PaginatedResult<T>(List<Error> errors)
	{
		return new PaginatedResult<T>()
		{
			Errors = [.. errors],
		};
	}
	public static implicit operator ActionResult(PaginatedResult<T> TPaginatedResult)
	{
		if (TPaginatedResult.StatusCode is null or 0)
		{
			if (TPaginatedResult.IsFailure)
			{
				if (TPaginatedResult.Data is null)
				{
					return new ObjectResult(TPaginatedResult)
					{
						StatusCode = 404,
					};
				}
				else
				{
					return new ObjectResult(TPaginatedResult)
					{
						StatusCode = 400,
					};
				}
			}
			else
			{
				return new OkObjectResult(TPaginatedResult);
			}
		}
		else
		{
			return new ObjectResult(TPaginatedResult)
			{
				StatusCode = TPaginatedResult.StatusCode,
			};
		}
	}
}