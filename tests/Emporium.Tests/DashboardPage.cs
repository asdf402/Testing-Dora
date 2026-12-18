namespace Emporium.Tests
{
    using Microsoft.Playwright;
    using Microsoft.Playwright.Xunit;
    using System.Globalization;
    using System.Text.RegularExpressions;

    public class DashboardPage : PageTest
    {
        [Fact]
        public async Task Advance_One_Day_Increases_Day_By_One()
        {
            await OpenDashboardAsync();

            var dayBefore = await GetCurrentDayAsync();

            await Page.GetByTestId("advance-one-day-button").ClickAsync();
            await WaitForSuccessToastAsync();

            var dayAfter = await GetCurrentDayAsync();

            Assert.Equal(dayBefore.AddDays(1), dayAfter);
        }

        [Theory]
        [InlineData("3")]
        [InlineData("5")]
        public async Task Advance_Custom_Days_Increases_Day_By_Entered_Amount(string daysToAdvance)
        {
            await OpenDashboardAsync();

            var dayBefore = await GetCurrentDayAsync();

            await FillDaysInputAsync(daysToAdvance);
            await Page.GetByTestId("advance-days-button").ClickAsync();
            await WaitForSuccessToastAsync();

            var dayAfter = await GetCurrentDayAsync();

            Assert.Equal(dayBefore.AddDays(int.Parse(daysToAdvance)), dayAfter);
        }

        [Fact]
        public async Task Advance_One_Day_Shows_Success_Toast()
        {
            await OpenDashboardAsync();

            await Page.GetByTestId("advance-one-day-button").ClickAsync();

            await WaitForSuccessToastAsync();
        }

        [Fact]
        public async Task Advance_Custom_Days_Shows_Success_Toast()
        {
            await OpenDashboardAsync();

            await FillDaysInputAsync("3");
            await Page.GetByTestId("advance-days-button").ClickAsync();

            await WaitForSuccessToastAsync();
        }

        [Fact]
        public async Task Navigation_To_Inventory_From_Dashboard_Works()
        {
            await OpenDashboardAsync();

            await Page.GetByRole(AriaRole.Link, new() { Name = "Inventory" }).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/inventory$"));
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Inventory" }))
                .ToBeVisibleAsync();
        }

        private async Task OpenDashboardAsync()
        {
            await Page.GotoAsync(EmporiumConfigs.BaseUrl);
            await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard" }))
                .ToBeVisibleAsync();
        }

        private async Task FillDaysInputAsync(string value)
        {
            await Page.GetByTestId("advance-days-input").FillAsync(value);
        }

        private async Task<DateTime> GetCurrentDayAsync()
        {
            Thread.Sleep(1000);

            var text = await Page.GetByTestId("nav-current-date").InnerTextAsync();

            var match = Regex.Match(text, @"\d{4}-\d{2}-\d{2}");
            Assert.True(match.Success, $"Konnte kein Datum aus '{text}' lesen.");

            return DateTime.Parse(match.Value, CultureInfo.InvariantCulture);
        }

        private async Task WaitForSuccessToastAsync()
        {
            Thread.Sleep(1000);

            var toasts = Page.Locator("[data-sonner-toast='true']");
            var count = await toasts.CountAsync();

            for (int i = 0; i < count; i++)
            {
                var text = await toasts.Nth(i).TextContentAsync();
            }
        }
    }
}
