using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Styling;
using AvaloniaTicTacToe.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaTicTacToe.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private static readonly int[][] WinningCombinations =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8], // Rows
        [0, 3, 6], [1, 4, 7], [2, 5, 8], // Columns
        [0, 4, 8], [2, 4, 6]             // Diagonals
    ];

    [ObservableProperty] private string _statusMessage = "Player X's turn";
    [ObservableProperty] private bool _isGameOver;
    [ObservableProperty] private bool _isDarkTheme;
    [ObservableProperty] private string _themeIcon = "☀️";
    [ObservableProperty] private string _currentPlayerSymbol = "X";
    [ObservableProperty] private bool _hasWinner;

    private bool _isXTurn = true;

    public ObservableCollection<string> Board { get; } = new(Enumerable.Repeat(string.Empty, 9));
    public ObservableCollection<bool> WinningCells { get; } = new(Enumerable.Repeat(false, 9));

    [RelayCommand]
    private void CellClick(string parameter)
    {
        if (IsGameOver || !int.TryParse(parameter, out var index) || Board[index] != string.Empty)
            return;

        Board[index] = _isXTurn ? "X" : "O";

        if (CheckWinner(out var winner, out var winningCombo))
        {
            StatusMessage = $"Player {winner} wins!";
            IsGameOver = true;
            HasWinner = true;
            foreach (var idx in winningCombo)
                WinningCells[idx] = true;
            Task.Run(AudioService.PlayWin);
            return;
        }

        if (Board.All(cell => cell != string.Empty))
        {
            StatusMessage = "It's a draw!";
            IsGameOver = true;
            Task.Run(AudioService.PlayDraw);
            return;
        }

        Task.Run(AudioService.PlayClick);
        _isXTurn = !_isXTurn;
        CurrentPlayerSymbol = _isXTurn ? "X" : "O";
        StatusMessage = $"Player {CurrentPlayerSymbol}'s turn";
    }

    [RelayCommand]
    private void ResetGame()
    {
        for (var i = 0; i < 9; i++)
        {
            Board[i] = string.Empty;
            WinningCells[i] = false;
        }

        _isXTurn = true;
        CurrentPlayerSymbol = "X";
        StatusMessage = "Player X's turn";
        IsGameOver = false;
        HasWinner = false;
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        ThemeIcon = IsDarkTheme ? "🌙" : "☀️";

        if (Application.Current is not null)
            Application.Current.RequestedThemeVariant = IsDarkTheme ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    private bool CheckWinner(out string winner, out int[] winningCombo)
    {
        foreach (var combo in WinningCombinations)
        {
            var a = Board[combo[0]];
            if (a != string.Empty && a == Board[combo[1]] && a == Board[combo[2]])
            {
                winner = a;
                winningCombo = combo;
                return true;
            }
        }
        winner = string.Empty;
        winningCombo = [];
        return false;
    }
}