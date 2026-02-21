namespace CallExternalApi.Contract.Filter;

public class RequestFilter
{

    [AliasAs("PageNumber")]
    public int pgenum { get; init; } = 1;

    [AliasAs("PageSize")]

    public int pgesize { get; init; } = 10;
}
