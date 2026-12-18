# Aurora's Emporium - Browser Testing

A C# test automation project designed to practice browser-based functional and end-to-end testing with Playwright and xUnit.

You can find the tests on the branch submission.

## Project Objective

The goal is to evaluate the functionality of the [Aurora's Emporium](https://emporium.deno.dev/) web application through automated browser interactions. This repository contains the test suite, not the application itself.

## Test Structure

The tests are grouped by page or functionality:

- `EmporiumReachable`: Application availability and HTTP response status.
- `DashboardPage`: Date progression and navigation.
- `InventoryPage`: Item details, item removal, sorting, adding items to the basket, and CSV downloads.
- `AddItemPage`: Item creation, form validation, cancellation, and item type and price formula interactions.
- `BasketPage`: Navigation from the basket to the inventory.

The suite uses Playwright's browser automation, locators, and assertions to simulate user interactions and check the resulting application behavior.

## Technologies

- C# / .NET 10
- Playwright for .NET
- xUnit

## Running the Tests

With the .NET 10 SDK and PowerShell installed, run the following commands from the repository root:

```bash
dotnet build Solution1.slnx
pwsh tests/Emporium.Tests/bin/Debug/net10.0/playwright.ps1 install
dotnet test Solution1.slnx
```

The target URL is defined in `tests/Emporium.Tests/EmporiumConfigs.cs`. Some tests reset and modify application data; only run them against a dedicated test instance.

## Project Status

The original test website is no longer reachable. As a result, the suite cannot currently be validated against its original target. The tests are retained as a browser automation exercise and can be adapted to a compatible, accessible deployment in the future.
