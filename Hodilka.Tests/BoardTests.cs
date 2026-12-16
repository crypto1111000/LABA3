using Hodilka;
using Xunit;

namespace Hodilka.Tests
{
    public class BoardTests
    {
        [Fact]
        public void Constructor_TooFewCells_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Board(new List<Cell> { new EmptyCell("Старт") }));
        }

        [Fact]
        public void FinishPosition_IsLastCell()
        {
            var board = new Board(new List<Cell>
            {
                new EmptyCell("Старт"),
                new SkipTurnCell("Пробка", 1),
                new EmptyCell("Финиш")
            });

            Assert.Equal(2, board.FinishPosition);
        }

        [Fact]
        public void CreateDefault_StartAndFinishAreEmptyCells()
        {
            Board board = Board.CreateDefault();

            // На старте и финише не должно быть действий, иначе правила ломаются.
            Assert.IsType<EmptyCell>(board.Cells[Board.StartPosition]);
            Assert.IsType<EmptyCell>(board.Cells[board.FinishPosition]);
        }
    }
}
