namespace Chat.Api.Domain.Models;

public record DataQueryRequest
{
    ///<summary>
    /// Filtering expressions like FilteringExpression=age>>10&FilteringExpression=StatusId==4 ...
    ///</summary>
    public List<string>? FilteringExpression { get; set; }

    /// <summary>
    /// Resource paging: PageIndex
    /// </summary>
    public int PageIndex { get; set; } = 0;

    /// <summary>
    /// Resource paging: PageSize count
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Resource sorting: Sorting Property Name. Attention: Given name property must be public.
    /// </summary>
    public string? SortPropName { get; set; }

    /// <summary>
    /// For resource searching: Search Term
    /// <summary>
    public string? SearchTerm { get; set; }
    /// <summary>
    /// Resource sorting: Sorting Direction
    /// </summary>
    public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
 }

public enum SortDirection
{
    Ascending = 1,
    Descending
}