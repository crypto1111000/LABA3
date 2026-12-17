using Hodilka;
using Xunit;

namespace Hodilka.Tests
{
    // Поле для тестов - в TestData: 0 Старт, 1 Улица, 2 Вперёд на 2, 3 Пробка, 4 Улица, 5 Финиш.
    public class GameTests
    {
        [Fact]
        public void Constructor_OnePlayer_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => new Game(TestData.CreateSmallBoard(), new List<Player> { new Player("Аня") }));
        }

        [Fact]
        public void MakeTurn_MovesPlayer_AndPassesTurn()
        {
            Game game = TestData.CreateGame();

            game.MakeTurn(new FixedDice(1));

            Assert.Equal(1, game.Players[0].Position);
            Assert.Equal("Боря", game.CurrentPlayer.Name);
        }

        [Fact]
        public void MakeTurn_LastPlayer_TurnGoesBackToFirst()
        {
            Game game = TestData.CreateGame();
            var dice = new FixedDice(1, 1);

            game.MakeTurn(dice);
            game.MakeTurn(dice);

            Assert.Equal(0, game.CurrentPlayerIndex);
        }

        [Fact]
        public void MakeTurn_ShiftCell_IsApplied()
        {
            Game game = TestData.CreateGame();

            // 0 + 2 = клетка 2 «Вперёд на 2» -> клетка 4.
            game.MakeTurn(new FixedDice(2));

            Assert.Equal(4, game.Players[0].Position);
        }

        [Fact]
        public void MakeTurn_SkipTurnCell_PlayerSkipsNextTurn()
        {
            Game game = TestData.CreateGame();
            // Аня -> Пробка (3), Боря -> 1, Аня пропускает ход.
            var dice = new FixedDice(3, 1);

            game.MakeTurn(dice);
            game.MakeTurn(dice);
            string result = game.MakeTurn(dice);

            Assert.Contains("пропускает ход", result);
            Assert.Equal(3, game.Players[0].Position);
            Assert.Equal(0, game.Players[0].SkipTurns);
            Assert.Equal("Боря", game.CurrentPlayer.Name);
        }

        [Fact]
        public void MakeTurn_ReachesFinish_GameIsOver()
        {
            Game game = TestData.CreateGame();

            // 6 очков с клетки 0 - больше, чем нужно до финиша (5): лишнее отбрасывается.
            game.MakeTurn(new FixedDice(6));

            Assert.True(game.IsOver);
            Assert.Equal("Аня", game.WinnerName);
            Assert.Equal(game.Board.FinishPosition, game.Players[0].Position);
        }

        [Fact]
        public void MakeTurn_AfterGameOver_Throws()
        {
            Game game = TestData.CreateGame();
            game.MakeTurn(new FixedDice(6));

            Assert.Throws<InvalidOperationException>(() => game.MakeTurn(new FixedDice(1)));
        }
    }
}
