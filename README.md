# Restaurant Management System

WPF desktop application for restaurant menu and order management, built for .NET 10 and Visual Studio 2026.

## Projects

- `Restaurant.Domain` — menu/order entities, rules, and repository interfaces.
- `Restaurant.Application` — menu, order, and settings use cases.
- `Restaurant.Infrastructure` — JSON repositories, atomic file writes, data paths, and file logging.
- `Restaurant.WPF` — WPF screens, ViewModels, commands, dialogs, navigation, and dependency injection.
- `Restaurant.Tests` — xUnit domain, service, and temporary-file repository tests.

## Run

On Windows with Visual Studio 2026 and the .NET 10 SDK (including the .NET desktop development workload):

```powershell
dotnet restore RestaurantManagementSystem.sln
dotnet build RestaurantManagementSystem.sln
dotnet test Restaurant.Tests/Restaurant.Tests.csproj
dotnet run --project Restaurant.WPF/Restaurant.WPF.csproj
```

## Data and logs

Persistent files are stored below `%LOCALAPPDATA%\RestaurantManagementSystem\`:

- `Data/menu.json`
- `Data/orders.json`
- `Data/settings.json`
- `Logs/app.log`

## Implemented workflows

- Add, edit, filter, sort, and delete menu entries. Editing preserves the ID. Deletion confirmation explains that order line snapshots retain their historical names and prices.
- Create orders with quantity, age, kitchen load, wait limit, delivery, and cooling-bag checks. Totals and calories update in the cart.
- Search/filter order history; inspect order details and change status through validated transitions. Completed and cancelled orders are terminal.
- View and search application log entries in the WPF Event Log screen; refresh reads the existing `Logs/app.log` file.
- Save restaurant settings to JSON.
- Run unit tests without launching WPF. Repository tests use unique temporary directories.

## Verification notes

The full solution builds successfully with .NET SDK 10.0.401 and targets .NET 10 using the Visual Studio 2026 solution format. The dashboard, menu editor, and create-order/cart workflow were visually checked on the previous .NET 8 target; the GUI has not been relaunched after retargeting.
