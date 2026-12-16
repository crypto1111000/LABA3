namespace Hodilka
{
    // Клетка-пропуск: игрок пропускает Turns ходов («Пробка», «Поломка»).
    public class SkipTurnCell : Cell
    {
        public SkipTurnCell(string name, int turns) : base(name)
        {
            if (turns <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(turns), turns, "Число пропускаемых ходов должно быть больше 0.");
            }

            Turns = turns;
        }

        // Сколько ходов пропускает игрок, попавший на клетку.
        public int Turns { get; }

        public override string Apply(Player player)
        {
            player.SkipTurns += Turns;

            return $"Пропуск ходов: {Turns}.";
        }

        // Метка на поле: «П2» - пропуск 2 ходов.
        public override string GetMark()
        {
            return $"П{Turns}";
        }
    }
}
