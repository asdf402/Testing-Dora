namespace Emporium.Tests
{
    using Microsoft.Playwright.Xunit;

    public class EmporiumReachable : PageTest
    {
        [Fact]
        public async Task Emporium_Is_Rachable()
        {
            var response = await Page.GotoAsync(EmporiumConfigs.BaseUrl);

            Assert.NotNull(response);
            Assert.True(response.Ok);
            Assert.Equal(200, response.Status);
        }
    }
}
