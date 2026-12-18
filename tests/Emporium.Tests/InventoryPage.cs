namespace Emporium.Tests
{
    using Microsoft.Playwright;
    using Microsoft.Playwright.Xunit;
    using System.Text.RegularExpressions;

    public class InventoryPage : PageTest
    {
        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            await OpenInventoryAsync();
            await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

            await ResetAppStateAsync();
        }

        private const string testItemName = "Diamond Ring";

        [Fact]
        public async Task Clicking_Item_Row_Opens_Detail_View()
        {
            var row = Page.Locator("tr").Filter(new() { HasText = testItemName }).First;
            await row.ClickAsync();

            await Expect(Page.GetByText("Back to Inventory", new() { Exact = false }))
                .ToBeVisibleAsync();

            await Expect(Page.Locator("body")).ToContainTextAsync(testItemName);
        }

        [Fact]
        public async Task View_Details_From_Row_Menu_Opens_Detail_View()
        {
            await OpenRowMenuAsync(testItemName);
            await Page.GetByRole(AriaRole.Menuitem, new() { Name = "View Details" }).ClickAsync();

            await Expect(Page.GetByText("Back to Inventory", new() { Exact = false }))
                .ToBeVisibleAsync();

            await Expect(Page.GetByText("Details", new() { Exact = true }))
                .ToBeVisibleAsync();

            await Expect(Page.Locator("body"))
                .ToContainTextAsync(testItemName);
        }

        [Fact]
        public async Task Remove_From_Row_Menu_Removes_Item_From_Inventory()
        {
            var beforeCount = await GetVisibleOccurrenceCountAsync(testItemName);

            await OpenRowMenuAsync(testItemName);
            await Page.GetByRole(AriaRole.Menuitem, new() { Name = "Remove" }).ClickAsync();

            await WaitForUiUpdateAsync();

            var afterCount = await GetVisibleOccurrenceCountAsync(testItemName);

            Assert.True(afterCount < beforeCount, $"'{testItemName}' wurde nicht entfernt.");
        }

        [Fact]
        public async Task Remove_From_Detail_View_Removes_Item_From_Inventory()
        {
            await Page.GetByText(testItemName, new() { Exact = true }).ClickAsync();
            await Page.GetByRole(AriaRole.Button, new() { Name = "Remove" }).ClickAsync();

            await WaitForUiUpdateAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/inventory$"));

            var item = Page.GetByText(testItemName, new() { Exact = true });
            Assert.False(await item.IsVisibleAsync());
        }

        [Fact]
        public async Task Add_To_Basket_Cancel_Closes_Dialog_And_Does_Not_Add_Item()
        {
            await OpenRowMenuAsync(testItemName);
            await Page.GetByRole(AriaRole.Menuitem, new() { Name = "Add to Basket" }).ClickAsync();

            await Expect(Page.GetByRole(AriaRole.Dialog)).ToBeVisibleAsync();

            await Page.GetByRole(AriaRole.Button, new() { Name = "Cancel" }).ClickAsync();

            await Expect(Page.GetByRole(AriaRole.Dialog)).Not.ToBeVisibleAsync();

            await GoToBasketAsync();

            await Expect(Page.GetByText("Your basket is empty", new() { Exact = false }))
                .ToBeVisibleAsync();
        }

        [Fact]
        public async Task Add_To_Basket_Confirm_Adds_Item_To_Basket()
        {
            await OpenRowMenuAsync(testItemName);
            await Page.GetByRole(AriaRole.Menuitem, new() { Name = "Add to Basket" }).ClickAsync();

            var dialog = Page.GetByRole(AriaRole.Dialog);
            await Expect(dialog).ToBeVisibleAsync();

            var quantityInput = dialog.Locator("input").First;
            await quantityInput.FillAsync("1");

            await dialog.GetByRole(AriaRole.Button, new() { Name = "Add to Basket" }).ClickAsync();

            await WaitForUiUpdateAsync();

            await GoToBasketAsync();

            await Expect(Page.GetByText(testItemName, new() { Exact = true }))
                .ToBeVisibleAsync();
        }

        [Fact]
        public async Task Clicking_Name_Header_Toggles_Sort_Order()
        {
            var firstBefore = await GetFirstItemNameAsync();

            await Page.GetByTestId("sort-button-name").ClickAsync();
            await WaitForUiUpdateAsync();

            var firstAfterFirstClick = await GetFirstItemNameAsync();

            await Page.GetByTestId("sort-button-name").ClickAsync();
            await WaitForUiUpdateAsync();

            var firstAfterSecondClick = await GetFirstItemNameAsync();

            Assert.NotEqual(firstBefore, firstAfterFirstClick);
            Assert.NotEqual(firstAfterFirstClick, firstAfterSecondClick);
        }

        [Fact]
        public async Task Export_Csv_Starts_Download()
        {
            var downloadTask = Page.WaitForDownloadAsync();

            if (!string.IsNullOrWhiteSpace("export-csv-button") &&
                "export-csv-button" != "HIER_EINTRAGEN_ODER_LEER_LASSEN")
            {
                await Page.GetByTestId("export-csv-button").ClickAsync();
            }
            else
            {
                await Page.GetByRole(AriaRole.Button, new() { Name = "Export CSV" }).ClickAsync();
            }

            var download = await downloadTask;

            Assert.NotNull(download);
            Assert.EndsWith(".csv", download.SuggestedFilename, StringComparison.OrdinalIgnoreCase);
        }

        private async Task OpenInventoryAsync()
        {
            await Page.GotoAsync(EmporiumConfigs.BaseUrl);
            await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

            await Page.GetByRole(AriaRole.Link, new() { Name = "Inventory" }).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/inventory$"));

            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Inventory" }))
                .ToBeVisibleAsync();
        }

        private async Task OpenRowMenuAsync(string itemName)
        {
            var row = GetRowByItemName(itemName);

            var menuButton = row.GetByRole(AriaRole.Button);

            if (await menuButton.CountAsync() > 0)
            {
                await menuButton.Last.ClickAsync();
                return;
            }

            await row.Locator("button").Last.ClickAsync();
        }

        private ILocator GetRowByItemName(string itemName)
        {
            return Page.Locator("tr").Filter(new() { HasText = itemName }).First;
        }

        private async Task<int> GetVisibleOccurrenceCountAsync(string text)
        {
            var locator = Page.GetByText(text, new() { Exact = true });
            return await locator.CountAsync();
        }

        private async Task<string> GetFirstItemNameAsync()
        {
            var firstRow = Page.Locator("tr").Nth(1);
            var firstCellText = await firstRow.Locator("td").First.InnerTextAsync();
            return firstCellText.Trim();
        }

        private async Task GoToBasketAsync()
        {
            if (!string.IsNullOrWhiteSpace("nav-link-basket") &&
                "nav-link-basket" != "HIER_EINTRAGEN_ODER_LEER_LASSEN")
            {
                await Page.GetByTestId("nav-link-basket").ClickAsync();
            }
            else
            {
                await Page.GetByRole(AriaRole.Link, new() { Name = "Basket" }).ClickAsync();
            }

            await Expect(Page).ToHaveURLAsync(new Regex(".*/basket$"));
        }

        private async Task WaitForUiUpdateAsync()
        {
            await Page.WaitForTimeoutAsync(1000);
        }

        private async Task ResetAppStateAsync()
        {
            await Page.GetByTestId("nav-reset-button").ClickAsync();

            var dialog = Page.GetByTestId("reset-dialog");
            await Expect(dialog).ToBeVisibleAsync();

            await dialog.GetByRole(AriaRole.Button, new() { Name = "Reset Everything" }).ClickAsync();

            await Expect(dialog).Not.ToBeVisibleAsync();
            await Page.WaitForTimeoutAsync(1000);
        }
    }
}
