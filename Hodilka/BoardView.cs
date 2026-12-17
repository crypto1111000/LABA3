namespace Hodilka
{
    /* Рисует игру в консоли, как поле настольной игры. Клетки идут змейкой:
       первый ряд слева направо, второй справа налево и т.д. В верхней строке клетки -
       её номер и метка, в нижней - номера игроков (фишки), которые на ней стоят. */
    public static class BoardView
    {
        // Клеток в одном ряду поля.
        public const int CellsPerRow = 7;

        // Ширина клетки в символах без рамки: в неё помещаются фишки всех 4 игроков («1 2 3 4 »).
        private const int CellWidth = 8;

        // Цвета фишек: у каждого игрока свой.
        private static readonly ConsoleColor[] PlayerColors =
        {
            ConsoleColor.Cyan, ConsoleColor.Magenta, ConsoleColor.Yellow, ConsoleColor.Green
        };

        // Рисует поле, а под ним - список игроков.
        public static void Draw(Game game)
        {
            int cellCount = game.Board.Cells.Count;
            int rowCount = GetRowCount(cellCount);

            List<int> positions = new List<int>();
            int offset = 0;

            for (int row = 0; row < rowCount; row++)
            {
                positions = GetRowPositions(row, cellCount);
                // Неполный ряд, идущий справа налево, прижимается к правому краю - змейка не рвётся.
                offset = row % 2 == 1 ? CellsPerRow - positions.Count : 0;

                // Верхняя рамка ряда закрывает и низ предыдущего (полного) ряда.
                DrawBorder(row == 0 ? positions.Count : CellsPerRow, 0);
                DrawLabels(game.Board, positions, offset);
                DrawTokens(game, positions, offset);
            }

            DrawBorder(positions.Count, offset);
            DrawLegend(game);
        }

        // Сколько рядов занимает поле. Деление с округлением вверх: неполный последний ряд тоже нужно нарисовать.
        public static int GetRowCount(int cellCount)
        {
            return (cellCount + CellsPerRow - 1) / CellsPerRow;
        }

        /* Номера клеток ряда row в том порядке, в котором они рисуются слева направо.
           Нечётные ряды (1, 3, ...) идут в обратную сторону - так получается змейка. */
        public static List<int> GetRowPositions(int row, int cellCount)
        {
            var positions = new List<int>();
            int first = row * CellsPerRow;
            int last = Math.Min(first + CellsPerRow, cellCount) - 1;

            for (int position = first; position <= last; position++)
            {
                positions.Add(position);
            }

            if (row % 2 == 1)
            {
                positions.Reverse();
            }

            return positions;
        }

        // Горизонтальная рамка вида +--------+--------+ на cellCount клеток со сдвигом offset клеток вправо.
        private static void DrawBorder(int cellCount, int offset)
        {
            string segment = new string('-', CellWidth) + "+";

            Console.WriteLine(Indent(offset) + "+" + string.Concat(Enumerable.Repeat(segment, cellCount)));
        }

        // Строка с номерами и метками клеток: |0 Старт |1       |2       |3 +3    |
        private static void DrawLabels(Board board, List<int> positions, int offset)
        {
            Console.Write(Indent(offset) + "|");

            foreach (int position in positions)
            {
                Console.Write(Fit($"{position} {GetLabel(board, position)}") + "|");
            }

            Console.WriteLine();
        }

        // Строка с фишками: в каждой клетке - цветные номера игроков, которые на ней стоят.
        private static void DrawTokens(Game game, List<int> positions, int offset)
        {
            Console.Write(Indent(offset) + "|");

            foreach (int position in positions)
            {
                string tokens = string.Empty;

                for (int i = 0; i < game.Players.Count; i++)
                {
                    if (game.Players[i].Position == position)
                    {
                        WriteInPlayerColor($"{i + 1} ", i);
                        tokens += $"{i + 1} ";
                    }
                }

                // Дописываем пробелы до ширины клетки (сами фишки уже выведены цветом).
                Console.Write(new string(' ', Math.Max(0, CellWidth - tokens.Length)) + "|");
            }

            Console.WriteLine();
        }

        // Пояснение меток и список игроков: номер фишки, имя, клетка, пропуски, чей ход.
        private static void DrawLegend(Game game)
        {
            Console.WriteLine("Метки: +N - вперёд на N клеток, -N - назад на N, ПN - пропуск N ходов.");

            for (int i = 0; i < game.Players.Count; i++)
            {
                Player player = game.Players[i];
                string skip = player.SkipTurns > 0 ? $", пропускает ходов: {player.SkipTurns}" : string.Empty;
                string turn = !game.IsOver && i == game.CurrentPlayerIndex ? "  <- ходит" : string.Empty;

                WriteInPlayerColor($"  {i + 1}", i);
                Console.WriteLine($" - {player.Name}: клетка {player.Position}{skip}{turn}");
            }

            Console.WriteLine();
        }

        // На старте и финише пишем название клетки, на остальных - метку (у обычной клетки она пустая).
        private static string GetLabel(Board board, int position)
        {
            Cell cell = board.Cells[position];

            return position == Board.StartPosition || position == board.FinishPosition
                ? cell.Name
                : cell.GetMark();
        }

        // Выводит текст цветом фишки игрока с номером playerIndex.
        private static void WriteInPlayerColor(string text, int playerIndex)
        {
            Console.ForegroundColor = PlayerColors[playerIndex % PlayerColors.Length];
            Console.Write(text);
            Console.ResetColor();
        }

        // Подгоняет текст точно под ширину клетки: длинный обрезает, короткий дополняет пробелами.
        private static string Fit(string text)
        {
            return text.Length > CellWidth ? text.Substring(0, CellWidth) : text.PadRight(CellWidth);
        }

        // Отступ слева на offset клеток (каждая клетка - CellWidth символов + 1 символ рамки).
        private static string Indent(int offset)
        {
            return new string(' ', offset * (CellWidth + 1));
        }
    }
}
