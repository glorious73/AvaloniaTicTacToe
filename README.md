# Tic Tac Toe

A cross-platform Tic Tac Toe game built with Avalonia UI and .NET 10.

## Features

- **Two-player gameplay** - Take turns playing as X and O
- **Win detection** - Automatic detection of winning combinations (rows, columns, diagonals)
- **Draw detection** - Recognizes when all cells are filled with no winner
- **Sound effects** - Audio feedback for moves, wins, and draws
- **Light/Dark theme** - Toggle between themes with automatic gradient backgrounds
- **Responsive design** - Works on desktop, mobile, and web browsers

## Requirements

- .NET 10 SDK
- For audio on Linux: `aplay` (usually pre-installed)
- For audio on macOS: `afplay` (built-in)

## Supported Platforms

| Platform | Status |
|----------|--------|
| Windows  | Supported |
| macOS    | Supported |
| Linux    | Supported |
| Android  | Supported |
| iOS      | Supported |
| Browser (WebAssembly) | Supported |

## Getting Started

### Clone the Repository

```bash
git clone <repository-url>
cd AvaloniaTicTacToe
```

### Build

```bash
dotnet build AvaloniaTicTacToe.sln
```

### Run

**Desktop (Windows/macOS/Linux):**
```bash
dotnet run --project AvaloniaTicTacToe.Desktop
```

**Browser (WebAssembly):**
```bash
dotnet run --project AvaloniaTicTacToe.Browser
```

## Project Structure

```
AvaloniaTicTacToe/
├── AvaloniaTicTacToe/              # Core shared library
│   ├── Assets/                     # Images and icons
│   ├── Services/                   # Audio service
│   ├── ViewModels/                 # MVVM ViewModels
│   └── Views/                      # Avalonia XAML views
├── AvaloniaTicTacToe.Desktop/      # Desktop host project
├── AvaloniaTicTacToe.Browser/      # WebAssembly host project
├── AvaloniaTicTacToe.Android/      # Android host project
└── AvaloniaTicTacToe.iOS/          # iOS host project
```

## How to Play

1. Launch the application
2. Player X goes first - click any empty cell to place your mark
3. Players alternate turns (X, then O, then X, etc.)
4. First player to get 3 in a row (horizontally, vertically, or diagonally) wins
5. If all 9 cells are filled with no winner, the game is a draw
6. Click "Reset Game" to start a new game
7. Click the sun/moon icon to toggle between light and dark themes

## Architecture

- **MVVM Pattern** - Uses CommunityToolkit.Mvvm for source-generated observable properties
- **Compiled Bindings** - Enabled by default for better performance
- **Cross-platform Audio** - Platform-specific audio playback (Console.Beep on Windows, afplay on macOS, aplay on Linux)
- **Theme Support** - ThemeDictionaries for automatic light/dark theme switching

## Dependencies

- [Avalonia UI](https://avaloniaui.net/) - Cross-platform UI framework
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) - MVVM source generators

## License

MIT License