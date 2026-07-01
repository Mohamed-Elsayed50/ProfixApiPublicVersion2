using ProfixApi.Enums;

namespace ProfixApi.Dtos.Shared;

public class ResponseDto<T>
{
    public ResponseStatusEnum Status { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public ResponseDto() { }
    public ResponseDto(ResponseStatusEnum status, T? data, string? message = null)
    {
        Status = status;
        Message = message;
        Data = data;
    }
}
