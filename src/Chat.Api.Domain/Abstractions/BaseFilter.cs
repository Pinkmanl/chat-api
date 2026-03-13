namespace Chat.Api.Domain.Abstractions;

public record BaseFilter
{
    private int _pageIndex = 0;
    private int _pageSize = 10;

    public int PageIndex
    {
        get => _pageIndex;
        set
        {
            if (value < 0)
            {
                _pageIndex = 0;
            }
            _pageIndex = value;
        }
    }

    /// <summary>
    /// Resource paging: PageSize count
    /// </summary>
    public int PageSize
    {
        get => _pageSize;
        set
        {
            if (value <= 0 || value > 100)
            {
                _pageSize = 10;
            }
            _pageSize = value;
        }
    }
}
