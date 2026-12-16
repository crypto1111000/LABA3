using Hodilka;
using Xunit;

namespace Hodilka.Tests
{
    public class CellTests
    {
        [Fact]
        public void EmptyCell_DoesNotChangePlayer()
        {
            var player = new Player("Аня") { Position = 4 };

            new EmptyCell("Улица").Apply(player);

            Assert.Equal(4, player.Position);
            Assert.Equal(0, player.SkipTurns);
        }

        [Fact]
        public void ShiftCell_Forward_MovesPlayerForward()
        {
            var player = new Player("Аня") { Position = 3 };

            new ShiftCell("Зелёная волна", 3).Apply(player);

            Assert.Equal(6, player.Position);
        }

        [Fact]
        public void ShiftCell_Back_DoesNotGoBeforeStart()
        {
            var player = new Player("Аня") { Position = 1 };

            new ShiftCell("Объезд", -5).Apply(player);

            Assert.Equal(Board.StartPosition, player.Position);
        }

        [Fact]
        public void ShiftCell_ZeroSteps_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ShiftCell("Ничего", 0));
        }

        [Fact]
        public void SkipTurnCell_AddsSkipTurns()
        {
            var player = new Player("Аня") { SkipTurns = 1 };

            new SkipTurnCell("Поломка", 2).Apply(player);

            Assert.Equal(3, player.SkipTurns);
        }

        [Fact]
        public void SkipTurnCell_ZeroTurns_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SkipTurnCell("Пробка", 0));
        }

        [Fact]
        public void GetMark_ShowsCellEffect()
        {
            Assert.Equal(string.Empty, new EmptyCell("Улица").GetMark());
            Assert.Equal("+3", new ShiftCell("Зелёная волна", 3).GetMark());
            Assert.Equal("-2", new ShiftCell("Объезд", -2).GetMark());
            Assert.Equal("П1", new SkipTurnCell("Пробка", 1).GetMark());
        }

        [Fact]
        public void Cell_EmptyName_Throws()
        {
            Assert.Throws<ArgumentException>(() => new EmptyCell(" "));
        }
    }
}
