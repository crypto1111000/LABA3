using System.Text.Json.Serialization;

namespace Hodilka
{
    /* Базовый класс клетки поля. Каждый вид клетки по-своему действует на игрока (метод Apply).
       Атрибуты JsonPolymorphic/JsonDerivedType нужны для сериализации: в JSON рядом с клеткой
       пишется поле "type", и при загрузке по нему создаётся объект нужного класса-наследника.
       Новый вид клетки = новый класс-наследник + одна строка JsonDerivedType. */
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(EmptyCell), "empty")]
    [JsonDerivedType(typeof(ShiftCell), "shift")]
    [JsonDerivedType(typeof(SkipTurnCell), "skip")]
    public abstract class Cell
    {
        // Конструктор для наследников: проверяет и сохраняет название клетки.
        protected Cell(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Название клетки не может быть пустым.", nameof(name));
            }

            Name = name.Trim();
        }

        // Название клетки, которое видит игрок («Пробка», «Зелёная волна» и т.п.).
        public string Name { get; }

        // Действие клетки на игрока, который на неё встал. Возвращает текст для вывода на экран.
        public abstract string Apply(Player player);

        /* Короткая метка клетки для рисунка поля («+3», «П1»). У обычной клетки метки нет.
           Это метод, а не свойство, поэтому в файл сохранения метка не попадает. */
        public virtual string GetMark()
        {
            return string.Empty;
        }
    }
}
