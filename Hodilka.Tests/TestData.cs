using Hodilka;

namespace Hodilka.Tests
{
    // Общие данные для тестов: маленькое поле, на котором легко посчитать ходы вручную.
    public static class TestData
    {
        /* Поле из 6 клеток:
           0 Старт, 1 Улица, 2 Вперёд на 2, 3 Пробка (пропуск 1 хода), 4 Улица, 5 Финиш. */
        public static Board CreateSmallBoard()
        {
            return new Board(new List<Cell>
            {
                new EmptyCell("Старт"),
                new EmptyCell("Улица"),
                new ShiftCell("Зелёная волна", 2),
                new SkipTurnCell("Пробка", 1),
                new EmptyCell("Улица"),
                new EmptyCell("Финиш")
            });
        }

        // Партия на маленьком поле с двумя игроками: Аня ходит первой.
        public static Game CreateGame()
        {
            return new Game(CreateSmallBoard(), new List<Player> { new Player("Аня"), new Player("Боря") });
        }
    }
}
