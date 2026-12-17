using System.Text.Json.Serialization;

namespace Hodilka
{
    // Партия: поле, игроки, чей сейчас ход и кто победил. Здесь находятся правила игры.
    public class Game
    {
        public const int MinPlayers = 2;
        public const int MaxPlayers = 4;

        private int _currentPlayerIndex;

        /* Новая партия: все фишки на старте, первым ходит первый игрок.
           Этот же конструктор вызывает JSON-сериализатор при загрузке (параметры board и players). */
        public Game(Board board, List<Player> players)
        {
            if (players == null || players.Count < MinPlayers || players.Count > MaxPlayers)
            {
                throw new ArgumentException($"Игроков должно быть от {MinPlayers} до {MaxPlayers}.", nameof(players));
            }

            Board = board ?? throw new ArgumentNullException(nameof(board));
            Players = players;
        }

        public Board Board { get; }

        public List<Player> Players { get; }

        /* Номер игрока, который ходит сейчас. Менять его может только сама игра (private set),
           но [JsonInclude] разрешает сериализатору сохранить и восстановить значение. */
        [JsonInclude]
        public int CurrentPlayerIndex
        {
            get => _currentPlayerIndex;
            private set
            {
                if (value < 0 || value >= Players.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(CurrentPlayerIndex), value, "Нет игрока с таким номером.");
                }

                _currentPlayerIndex = value;
            }
        }

        // Имя победителя; null, пока игра не закончена.
        [JsonInclude]
        public string? WinnerName { get; private set; }

        // Вычисляемые свойства: в файл не сохраняются.
        [JsonIgnore]
        public Player CurrentPlayer => Players[CurrentPlayerIndex];

        [JsonIgnore]
        public bool IsOver => WinnerName != null;

        /* Один ход текущего игрока. Если он пропускает ход - уменьшаем счётчик пропусков,
           иначе бросаем кубик и двигаем фишку. Затем ход переходит к следующему игроку.
           Возвращает текст о том, что произошло. */
        public string MakeTurn(IDice dice)
        {
            if (IsOver)
            {
                throw new InvalidOperationException("Игра уже закончена.");
            }

            Player player = CurrentPlayer;
            string result;

            if (player.SkipTurns > 0)
            {
                player.SkipTurns--;
                result = $"{player.Name} пропускает ход.";
            }
            else
            {
                result = MovePlayer(player, dice.Roll());
            }

            if (!IsOver)
            {
                CurrentPlayerIndex = (CurrentPlayerIndex + 1) % Players.Count;
            }

            return result;
        }

        /* Двигает фишку на points клеток и применяет действие клетки.
           За финиш фишка не уходит: лишние очки отбрасываются. */
        private string MovePlayer(Player player, int points)
        {
            player.Position = Math.Min(player.Position + points, Board.FinishPosition);

            Cell cell = Board.Cells[player.Position];
            // TrimEnd убирает лишний пробел, если клетка ничего не сделала (пустое сообщение).
            string result = $"{player.Name} выбросил {points} и встал на клетку {player.Position} «{cell.Name}». {cell.Apply(player)}".TrimEnd();

            // Клетка-сдвиг могла перенести фишку за финиш - возвращаем на финиш.
            player.Position = Math.Min(player.Position, Board.FinishPosition);

            if (player.Position == Board.FinishPosition)
            {
                WinnerName = player.Name;
                result += $" {player.Name} доехал до финиша!";
            }

            return result;
        }
    }
}
