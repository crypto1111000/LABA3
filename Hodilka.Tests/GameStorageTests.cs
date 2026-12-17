using Hodilka;
using Xunit;

namespace Hodilka.Tests
{
    // Проверка сохранения и загрузки: после Save + Load партия должна быть такой же, как до сохранения.
    public class GameStorageTests : IDisposable
    {
        // Временный файл для каждого теста; удаляется в Dispose.
        private readonly string _path = Path.GetTempFileName();

        public void Dispose()
        {
            File.Delete(_path);
        }

        [Fact]
        public void SaveAndLoad_RestoresGameState()
        {
            Game game = TestData.CreateGame();
            // Аня встаёт на Пробку (клетка 3, пропуск хода), ход переходит к Боре.
            game.MakeTurn(new FixedDice(3));

            GameStorage.Save(game, _path);
            Game loaded = GameStorage.Load(_path);

            Assert.Equal(game.CurrentPlayerIndex, loaded.CurrentPlayerIndex);
            Assert.Equal(game.WinnerName, loaded.WinnerName);
            Assert.Equal(game.Players.Count, loaded.Players.Count);

            for (int i = 0; i < game.Players.Count; i++)
            {
                Assert.Equal(game.Players[i].Name, loaded.Players[i].Name);
                Assert.Equal(game.Players[i].Position, loaded.Players[i].Position);
                Assert.Equal(game.Players[i].SkipTurns, loaded.Players[i].SkipTurns);
            }
        }

        [Fact]
        public void SaveAndLoad_RestoresCellTypes()
        {
            Game game = TestData.CreateGame();

            GameStorage.Save(game, _path);
            Game loaded = GameStorage.Load(_path);

            // Клетки должны восстановиться как объекты тех же классов и с теми же параметрами.
            Assert.Equal(game.Board.Cells.Count, loaded.Board.Cells.Count);
            Assert.IsType<EmptyCell>(loaded.Board.Cells[0]);
            Assert.Equal(2, Assert.IsType<ShiftCell>(loaded.Board.Cells[2]).Steps);
            Assert.Equal(1, Assert.IsType<SkipTurnCell>(loaded.Board.Cells[3]).Turns);
        }

        [Fact]
        public void LoadedGame_CanBeContinued()
        {
            Game game = TestData.CreateGame();
            game.MakeTurn(new FixedDice(1));

            GameStorage.Save(game, _path);
            Game loaded = GameStorage.Load(_path);
            loaded.MakeTurn(new FixedDice(5));

            // После загрузки ходит Боря, 5 очков с клетки 0 - финиш.
            Assert.Equal("Боря", loaded.WinnerName);
        }

        [Fact]
        public void Load_CorruptedFile_ThrowsInvalidDataException()
        {
            File.WriteAllText(_path, "это не JSON");

            Assert.Throws<InvalidDataException>(() => GameStorage.Load(_path));
        }

        [Fact]
        public void Load_InvalidValues_ThrowsInvalidDataException()
        {
            // Игрок всего один - конструктор Game это запрещает.
            File.WriteAllText(_path,
                "{\"Board\":{\"Cells\":[{\"type\":\"empty\",\"Name\":\"А\"},{\"type\":\"empty\",\"Name\":\"Б\"}]}," +
                "\"Players\":[{\"Name\":\"Аня\",\"Position\":0,\"SkipTurns\":0}],\"CurrentPlayerIndex\":0}");

            Assert.Throws<InvalidDataException>(() => GameStorage.Load(_path));
        }
    }
}
