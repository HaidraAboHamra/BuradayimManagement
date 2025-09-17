namespace BuradayimManagement;


public class Error
{
	public string Message { get; set; } = string.Empty;
    public int? Code { get; set; } = 0;
	public Error(string Message,int Code=0)
	{
		this.Message = Message;
		this.Code = Code;
	}

	public Error()
	{

	}

    public static implicit operator Error(string error)
    {
        return new Error(error);
    }
    public static implicit operator string(Error error)
    {
        return $"{error?.Code}:{error.Message}";
    }



}
