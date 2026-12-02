using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Paging;

public sealed class PagedQueryTests
{
    [Fact]
    public void Validate_AcceptsDefaults()
    {
        var query = new PagedQuery();

        query.Validate();
    }

    [Theory]
    [InlineData(0, 20, "PageNumber")]
    [InlineData(1, 0, "PageSize")]
    [InlineData(1, 101, "PageSize")]
    public void Validate_RejectsInvalidPageBounds(int pageNumber, int pageSize, string parameterName)
    {
        var query = new PagedQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var exception = Assert.Throws<ArgumentOutOfRangeException>(query.Validate);

        Assert.Equal(parameterName, exception.ParamName);
    }
}
