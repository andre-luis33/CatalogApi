namespace CatalogApi.Common.Dtos.Request;

public class GetDataPaginatedRequestDto
{
	protected readonly int _maxPageSize = 50;
	protected int _pageSize = 10;
	public int PageNumber { get; set; } = 1;
	public int PageSize
	{
		get => _pageSize;
		set => _pageSize = (value > _maxPageSize) ? _maxPageSize : value;
	}
}
