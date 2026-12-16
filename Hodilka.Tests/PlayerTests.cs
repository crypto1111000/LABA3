using Hodilka;
using Xunit;

namespace Hodilka.Tests
{
    public class PlayerTests
    {
        [Fact]
        public void Constructor_TrimsName_AndStartsAtStart()
        {
            var player = new Player("  Аня  ");

            Assert.Equal("Аня", player.Name);
            Assert.Equal(Board.StartPosition, player.Position);
            Assert.Equal(0, player.SkipTurns);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_EmptyName_Throws(string name)
        {
            Assert.Throws<ArgumentException>(() => new Player(name));
        }

        [Fact]
        public void Position_Negative_Throws()
        {
            var player = new Player("Аня");

            Assert.Throws<ArgumentOutOfRangeException>(() => player.Position = -1);
        }

        [Fact]
        public void SkipTurns_Negative_Throws()
        {
            var player = new Player("Аня");

            Assert.Throws<ArgumentOutOfRangeException>(() => player.SkipTurns = -1);
        }
    }
}
