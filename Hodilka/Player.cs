namespace Hodilka
{
    // Игрок (водитель такси): имя, клетка, на которой стоит фишка, и число пропускаемых ходов.
    public class Player
    {
        private int _position;
        private int _skipTurns;

        /* Конструктор с именем. Имя параметра совпадает с именем свойства (name -> Name),
           поэтому JSON-сериализатор вызывает этот конструктор при загрузке игры. */
        public Player(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя игрока не может быть пустым.", nameof(name));
            }

            Name = name.Trim();
        }

        // Имя игрока; после создания не меняется.
        public string Name { get; }

        // Номер клетки, на которой стоит фишка (0 - старт). Отрицательный номер запрещён.
        public int Position
        {
            get => _position;
            set
            {
                if (value < Board.StartPosition)
                {
                    throw new ArgumentOutOfRangeException(nameof(Position), value, "Номер клетки не может быть отрицательным.");
                }

                _position = value;
            }
        }

        // Сколько ходов игрок ещё пропускает. Отрицательное значение запрещено.
        public int SkipTurns
        {
            get => _skipTurns;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(SkipTurns), value, "Число пропускаемых ходов не может быть отрицательным.");
                }

                _skipTurns = value;
            }
        }
    }
}
