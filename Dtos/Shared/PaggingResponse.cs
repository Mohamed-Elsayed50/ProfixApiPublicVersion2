namespace ProfixApi.Dtos.Shared;


public class PaggingResponse<T>
{

    public T? Data { get; set; }
    public int TotalCount { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }

    public PaggingResponse() { }
    public PaggingResponse(T? data, int totalCount, int pageIndex = 0, int pageSize = 10)
    {
        Data = data;
        TotalCount = totalCount;
        PageIndex = pageIndex;
        PageSize = pageSize;
    }

}
