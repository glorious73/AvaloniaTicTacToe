# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build Commands

```bash
# Build entire solution
dotnet build AvaloniaTicTacToe.sln

# Build specific platform
dotnet build AvaloniaTicTacToe.Desktop/AvaloniaTicTacToe.Desktop.csproj

# Run desktop app
dotnet run --project AvaloniaTicTacToe.Desktop

# Run browser app (WebAssembly)
dotnet run --project AvaloniaTicTacToe.Browser
```

## Architecture

This is a cross-platform Avalonia UI TicTacToe application targeting .NET 10 with the following structure:

- **AvaloniaTicTacToe/** - Core shared library containing all UI and business logic
  - Uses MVVM pattern with CommunityToolkit.Mvvm for source-generated observable properties
  - ViewModels inherit from `ViewModelBase` (which extends `ObservableObject`)
  - `ViewLocator` automatically resolves Views from ViewModels via naming convention (e.g., `MainViewModel` → `MainView`)
  - Compiled bindings enabled by default (`AvaloniaUseCompiledBindingsByDefault`)

- **Platform Projects** - Thin host projects that reference the core library:
  - `AvaloniaTicTacToe.Desktop/` - Windows/macOS/Linux (net10.0)
  - `AvaloniaTicTacToe.Browser/` - WebAssembly (net10.0-browser)
  - `AvaloniaTicTacToe.Android/` - Android (net10.0-android, min SDK 21)
  - `AvaloniaTicTacToe.iOS/` - iOS (net10.0-ios, min 13.0)

## Key Patterns

- **Observable Properties**: Use `[ObservableProperty]` attribute on private fields (e.g., `[ObservableProperty] private string _greeting`)
- **View-ViewModel Binding**: Views use `x:DataType` for compiled bindings to their ViewModels
- **Central Package Management**: All NuGet versions defined in `Directory.Packages.props`
- **Fluent Theme**: Uses Avalonia's FluentTheme with system theme variant detection