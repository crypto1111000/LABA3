using Xunit;

namespace Hodilka.Tests
{
    // Проверка раскладки поля змейкой (BoardView.CellsPerRow = 7 клеток в ряду).
    public class BoardViewTests
    {
        [Theory]
        [InlineData(21, 3)]
        [InlineData(10, 2)]
        [InlineData(7, 1)]
        public void GetRowCount_RoundsUp(int cellCount, int expectedRows)
        {
            Assert.Equal(expectedRows, BoardView.GetRowCount(cellCount));
        }

        [Fact]
        public void GetRowPositions_FirstRow_GoesLeftToRight()
        {
            Assert.Equal(new List<int> { 0, 1, 2, 3, 4, 5, 6 }, BoardView.GetRowPositions(0, 21));
        }

        [Fact]
        public void GetRowPositions_SecondRow_GoesRightToLeft()
        {
            Assert.Equal(new List<int> { 13, 12, 11, 10, 9, 8, 7 }, BoardView.GetRowPositions(1, 21));
        }

        [Fact]
        public void GetRowPositions_ShortLastRow_HasOnlyRemainingCells()
        {
            // 10 клеток: во втором ряду остаются клетки 7, 8, 9 (справа налево).
            Assert.Equal(new List<int> { 9, 8, 7 }, BoardView.GetRowPositions(1, 10));
        }
    }
}
