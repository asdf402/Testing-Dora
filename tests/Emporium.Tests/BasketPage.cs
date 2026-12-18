namespace Emporium.Tests
{
    using Microsoft.Playwright;
    using Microsoft.Playwright.Xunit;
    using System.Text.RegularExpressions;
    using Xunit;

    public class BasketPage : PageTest
    {
        [Fact]
        public async Task Browse_Inventory_Button_Navigates_To_Inventory()
        {
            await OpenBasketAsync();

            await Page.GetByRole(AriaRole.Button, new() { Name = "Browse Inventory" }).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/inventory$"));
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Inventory" }))
                .ToBeVisibleAsync();
        }

        private async Task OpenBasketAsync()
        {
            await Page.GotoAsync(EmporiumConfigs.BaseUrl);
            await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

            await Page.GetByRole(AriaRole.Link, new() { Name = "Basket" }).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/basket$"));
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Basket" }))
                .ToBeVisibleAsync();
        }
    }
}
