using System.Text.Json.Serialization;

namespace Hodilka
{
    // Игровое поле: цепочка клеток от старта (первая клетка) до финиша (последняя клетка).
    public class Board
    {
        // Номер стартовой клетки.
        public const int StartPosition = 0;

        // Меньше двух клеток - нет ни пути, ни отдельного финиша.
        public const int MinCellCount = 2;

        // Конструктор принимает готовый список клеток (по имени cells его находит JSON-сериализатор).
        public Board(List<Cell> cells)
        {
            if (cells == null || cells.Count < MinCellCount)
            {
                throw new ArgumentException($"На поле должно быть не меньше {MinCellCount} клеток.", nameof(cells));
            }

            Cells = cells;
        }

        // Клетки поля по порядку.
        public List<Cell> Cells { get; }

        // Номер финишной клетки. Вычисляется из Cells, поэтому в файл не сохраняется (JsonIgnore).
        [JsonIgnore]
        public int FinishPosition => Cells.Count - 1;

        // Стандартное поле «Такси»: 21 клетка с несколькими особыми клетками.
        public static Board CreateDefault()
        {
            var cells = new List<Cell>
            {
                new EmptyCell("Старт"),
                new EmptyCell("Улица"),
                new EmptyCell("Улица"),
                new ShiftCell("Зелёная волна", 3),
                new EmptyCell("Улица"),
                new SkipTurnCell("Пробка", 1),
                new EmptyCell("Улица"),
                new ShiftCell("Объезд", -2),
                new EmptyCell("Улица"),
                new EmptyCell("Улица"),
                new ShiftCell("Короткий путь", 4),
                new EmptyCell("Улица"),
                new SkipTurnCell("Поломка", 2),
                new EmptyCell("Улица"),
                new ShiftCell("Перекрыта дорога", -5),
                new EmptyCell("Улица"),
                new EmptyCell("Улица"),
                new SkipTurnCell("Пробка", 1),
                new EmptyCell("Улица"),
                new ShiftCell("Ремонт дороги", -3),
                new EmptyCell("Финиш")
            };

            return new Board(cells);
        }
    }
}
