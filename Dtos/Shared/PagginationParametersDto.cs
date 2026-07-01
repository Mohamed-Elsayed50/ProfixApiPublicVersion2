namespace ProfixApi.Dtos.Shared;

public class PagginationParametersDto
{
    public string? Search { get; set; } = null;
    public int PageNumber { get; set; } = 1;
    public int PagesSize { get; set; } = 10;
}
