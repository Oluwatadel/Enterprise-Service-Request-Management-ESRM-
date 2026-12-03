using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Paging;

public sealed class PagedResultTests
{
    [Theory]
    [InlineData(0, 20, 0)]
    [InlineData(20, 20, 1)]
    [InlineData(21, 20, 2)]
    [InlineData(100, 25, 4)]
    public void TotalPages_RoundsUpToCoverAllItems(int totalCount, int pageSize, int expectedPages)
    {
        var result = new PagedResult<int>([], 1, pageSize, totalCount);

        Assert.Equal(expectedPages, result.TotalPages);
    }

    [Fact]
    public void PageNavigation_ReflectsCurrentPageAndPageCount()
    {
        var firstPage = new PagedResult<int>([], 1, 10, 25);
        var middlePage = new PagedResult<int>([], 2, 10, 25);
        var lastPage = new PagedResult<int>([], 3, 10, 25);

        Assert.False(firstPage.HasPreviousPage);
        Assert.True(firstPage.HasNextPage);
        Assert.True(middlePage.HasPreviousPage);
        Assert.True(middlePage.HasNextPage);
        Assert.True(lastPage.HasPreviousPage);
        Assert.False(lastPage.HasNextPage);
    }
}
