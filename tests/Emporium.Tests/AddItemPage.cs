namespace Emporium.Tests
{
    using System.Text.RegularExpressions;
    using Microsoft.Playwright;
    using Microsoft.Playwright.Xunit;
    using Xunit;

    public class AddItemPage : PageTest
    {
        private const string TestItemName = "UI Test Item 123";

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();
            await OpenAddItemAsync();
            await ResetAppStateAsync();
            await OpenAddItemAsync();
        }

        [Fact]
        public async Task Cancel_Navigates_Back_To_Inventory()
        {
            await Page.GetByRole(AriaRole.Button, new() { Name = "Cancel" }).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/inventory$"));
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Inventory" }))
                .ToBeVisibleAsync();
        }

        [Fact]
        public async Task Add_To_Inventory_Without_Name_Does_Not_Create_Item()
        {
            await FillDefaultRequiredFieldsExceptNameAsync();

            await Page.GetByRole(AriaRole.Button, new() { Name = "Add to Inventory" }).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/add$"));
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Add Item" }))
                .ToBeVisibleAsync();
        }

        [Fact]
        public async Task Add_To_Inventory_With_Valid_Data_Creates_Item_And_Navigates_To_Inventory()
        {
            await FillValidRegularItemAsync(TestItemName);

            await Page.GetByRole(AriaRole.Button, new() { Name = "Add to Inventory" }).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/inventory$"));
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Inventory" }))
                .ToBeVisibleAsync();

            await Expect(Page.Locator("body")).ToContainTextAsync(TestItemName);
        }

        [Fact]
        public async Task Selecting_Different_Item_Type_Changes_Form_State()
        {
            await Page.GetByRole(AriaRole.Button, new() { Name = "Toxic" }).ClickAsync();
            await WaitForUiUpdateAsync();

            await Expect(Page.Locator("body")).ToContainTextAsync("Toxic");
        }

        [Fact]
        public async Task Toggling_Plus_Minus_Updates_Formula_Text()
        {
            var formulaBefore = await GetFormulaTextAsync();

            await ClickFirstPlusMinusToggleAsync();
            await WaitForUiUpdateAsync();

            var formulaAfter = await GetFormulaTextAsync();

            Assert.NotEqual(formulaBefore, formulaAfter);
        }

        private async Task OpenAddItemAsync()
        {
            await Page.GotoAsync(EmporiumConfigs.BaseUrl);
            await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

            await Page.GetByRole(AriaRole.Link, new() { Name = "Add Item" }).ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex(".*/add$"));
            await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Add Item" }))
                .ToBeVisibleAsync();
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

        private async Task FillDefaultRequiredFieldsExceptNameAsync()
        {
            await FillNumericDefaultsAsync();
        }

        private async Task FillValidRegularItemAsync(string itemName)
        {
            await Page.GetByLabel("Name").FillAsync(itemName);
            await FillNumericDefaultsAsync();
        }

        private async Task FillNumericDefaultsAsync()
        {
            await Page.GetByLabel("Sell-In (days)").FillAsync("10");
            await Page.GetByLabel("Quantity").FillAsync("1");
            await Page.GetByLabel("Quality").FillAsync("20");
            await Page.GetByLabel("Base Price").FillAsync("10");
        }

        private async Task<string> GetFormulaTextAsync()
        {
            var bodyText = await Page.InnerTextAsync("body");
            var match = Regex.Match(bodyText, @"Formula:\s*(.+)");

            Assert.True(match.Success, $"Konnte keinen Formula-Text im Seitentext finden.\n{bodyText}");

            return match.Groups[1].Value.Trim();
        }

        private async Task ClickFirstPlusMinusToggleAsync()
        {
            await Page.GetByTestId("formula-term-1-toggle-sign").ClickAsync();
        }

        private async Task WaitForUiUpdateAsync()
        {
            await Page.WaitForTimeoutAsync(1000);
        }
    }
}
