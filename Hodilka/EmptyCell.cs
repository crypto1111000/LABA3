namespace Hodilka
{
    // Обычная клетка: ничего не делает с игроком.
    public class EmptyCell : Cell
    {
        public EmptyCell(string name) : base(name)
        {
        }

        // Действия нет, поэтому и сообщения нет.
        public override string Apply(Player player)
        {
            return string.Empty;
        }
    }
}
