namespace Hodilka
{
    // Обычный шестигранный кубик со случайными очками.
    public class Dice : IDice
    {
        public const int MinValue = 1;
        public const int MaxValue = 6;

        // Возвращает случайное число от MinValue до MaxValue включительно
        // (верхняя граница у Random.Next не входит в диапазон, поэтому + 1).
        public int Roll()
        {
            return Random.Shared.Next(MinValue, MaxValue + 1);
        }
    }
}
