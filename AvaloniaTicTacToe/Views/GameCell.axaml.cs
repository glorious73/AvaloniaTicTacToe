using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;

namespace AvaloniaTicTacToe.Views;

public partial class GameCell : UserControl
{
    public static readonly StyledProperty<string> CellValueProperty =
        AvaloniaProperty.Register<GameCell, string>(nameof(CellValue), string.Empty);

    public static readonly StyledProperty<string> CurrentPlayerProperty =
        AvaloniaProperty.Register<GameCell, string>(nameof(CurrentPlayer), "X");

    public static readonly StyledProperty<bool> IsWinningCellProperty =
        AvaloniaProperty.Register<GameCell, bool>(nameof(IsWinningCell), false);

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<GameCell, ICommand?>(nameof(Command));

    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<GameCell, object?>(nameof(CommandParameter));

    public string CellValue
    {
        get => GetValue(CellValueProperty);
        set => SetValue(CellValueProperty, value);
    }

    public string CurrentPlayer
    {
        get => GetValue(CurrentPlayerProperty);
        set => SetValue(CurrentPlayerProperty, value);
    }

    public bool IsWinningCell
    {
        get => GetValue(IsWinningCellProperty);
        set => SetValue(IsWinningCellProperty, value);
    }

    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public GameCell()
    {
        InitializeComponent();
    }
}