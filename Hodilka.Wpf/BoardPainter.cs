using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Hodilka.Wpf
{
    /* Рисует поле в окне: клетки змейкой (раскладка та же, что у консольного BoardView)
       и цветные фишки игроков на них. Каждый раз поле строится заново - для 21 клетки это быстро. */
    public static class BoardPainter
    {
        // Диаметр фишки в пикселях.
        private const double TokenSize = 22;

        // Цвета фишек: у каждого игрока свой (по номеру игрока).
        private static readonly Brush[] PlayerBrushes =
        {
            Brushes.DeepSkyBlue, Brushes.MediumOrchid, Brushes.Gold, Brushes.LimeGreen
        };

        // Очищает сетку grid и заново рисует в ней все клетки поля с фишками.
        public static void Draw(Grid grid, Game game)
        {
            int cellCount = game.Board.Cells.Count;
            int rowCount = BoardView.GetRowCount(cellCount);

            grid.Children.Clear();
            grid.RowDefinitions.Clear();
            grid.ColumnDefinitions.Clear();

            for (int row = 0; row < rowCount; row++)
            {
                grid.RowDefinitions.Add(new RowDefinition());
            }

            for (int column = 0; column < BoardView.CellsPerRow; column++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            for (int row = 0; row < rowCount; row++)
            {
                List<int> positions = BoardView.GetRowPositions(row, cellCount);
                // Неполный ряд, идущий справа налево, прижимается к правому краю - змейка не рвётся.
                int offset = row % 2 == 1 ? BoardView.CellsPerRow - positions.Count : 0;

                for (int i = 0; i < positions.Count; i++)
                {
                    UIElement cellView = CreateCell(game, positions[i]);
                    Grid.SetRow(cellView, row);
                    Grid.SetColumn(cellView, offset + i);
                    grid.Children.Add(cellView);
                }
            }
        }

        // Кружок-фишка с номером игрока (используется и на поле, и в списке игроков).
        public static UIElement CreateToken(int playerIndex)
        {
            return new Border
            {
                Width = TokenSize,
                Height = TokenSize,
                CornerRadius = new CornerRadius(TokenSize / 2),
                Background = PlayerBrushes[playerIndex % PlayerBrushes.Length],
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(1),
                Child = new TextBlock
                {
                    Text = (playerIndex + 1).ToString(),
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
        }

        // Одна клетка: номер, название с меткой («Пробка П1») и фишки игроков, которые на ней стоят.
        private static UIElement CreateCell(Game game, int position)
        {
            Cell cell = game.Board.Cells[position];
            string mark = cell.GetMark();

            var tokens = new WrapPanel();

            for (int i = 0; i < game.Players.Count; i++)
            {
                if (game.Players[i].Position == position)
                {
                    tokens.Children.Add(CreateToken(i));
                }
            }

            var content = new StackPanel();
            content.Children.Add(new TextBlock { Text = position.ToString(), FontWeight = FontWeights.Bold });
            content.Children.Add(new TextBlock
            {
                Text = mark.Length > 0 ? $"{cell.Name} {mark}" : cell.Name,
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap
            });
            content.Children.Add(tokens);

            return new Border
            {
                Background = GetCellBrush(game.Board, position),
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(4),
                Margin = new Thickness(2),
                Padding = new Thickness(4),
                Child = content
            };
        }

        // Цвет клетки по её виду: старт и финиш, вперёд, назад, пропуск хода, обычная.
        private static Brush GetCellBrush(Board board, int position)
        {
            if (position == Board.StartPosition || position == board.FinishPosition)
            {
                return Brushes.LightSkyBlue;
            }

            return board.Cells[position] switch
            {
                ShiftCell shift when shift.Steps > 0 => Brushes.LightGreen,
                ShiftCell => Brushes.LightCoral,
                SkipTurnCell => Brushes.NavajoWhite,
                _ => Brushes.White
            };
        }
    }
}
