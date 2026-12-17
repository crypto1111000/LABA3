using Hodilka;

namespace Hodilka.Tests
{
    // Кубик для тестов: возвращает заранее заданные очки по очереди, чтобы результат хода был известен.
    public class FixedDice : IDice
    {
        private readonly Queue<int> _values;

        public FixedDice(params int[] values)
        {
            _values = new Queue<int>(values);
        }

        public int Roll()
        {
            return _values.Dequeue();
        }
    }
}
