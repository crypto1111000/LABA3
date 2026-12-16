namespace Hodilka
{
    // Клетка-сдвиг: переносит фишку вперёд (Steps > 0) или назад (Steps < 0).
    public class ShiftCell : Cell
    {
        // Имена параметров совпадают с именами свойств - так JSON-сериализатор находит конструктор.
        public ShiftCell(string name, int steps) : base(name)
        {
            if (steps == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(steps), steps, "Сдвиг на 0 клеток не имеет смысла.");
            }

            Steps = steps;
        }

        // На сколько клеток сдвигается фишка; знак задаёт направление.
        public int Steps { get; }

        /* Сдвигает фишку. Назад - не дальше старта (иначе номер клетки стал бы отрицательным).
           Вперёд за финиш выйти нельзя - это проверяет Game, потому что размер поля знает только он. */
        public override string Apply(Player player)
        {
            player.Position = Math.Max(Board.StartPosition, player.Position + Steps);

            return Steps > 0
                ? $"Вперёд на {Steps}."
                : $"Назад на {-Steps}.";
        }

        // Метка на поле: «+3» - вперёд на 3, «-2» - назад на 2.
        public override string GetMark()
        {
            return Steps > 0 ? $"+{Steps}" : Steps.ToString();
        }
    }
}
