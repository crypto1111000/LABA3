namespace Hodilka
{
    // Ввод значений с консоли: каждый метод повторяет запрос до получения корректного значения.
    public static class ConsoleInput
    {
        // Читает непустую строку и отбрасывает пробелы в начале и в конце.
        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                string line = ReadLine(prompt);

                if (!string.IsNullOrWhiteSpace(line))
                {
                    return line.Trim();
                }

                Console.WriteLine("Значение не может быть пустым, повторите ввод.");
            }
        }

        // Читает целое число из диапазона [min; max].
        public static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                string line = ReadLine(prompt);

                if (int.TryParse(line, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Введите целое число в диапазоне [{min}; {max}].");
            }
        }

        // Читает ответ «да/нет»: 1 - true, 0 - false.
        public static bool ReadBool(string prompt)
        {
            return ReadInt(prompt, 0, 1) == 1;
        }

        /* Выводит приглашение и читает строку. Если поток ввода закрыт (Ctrl+Z),
           ReadLine() возвращает null, и метод выбрасывает EndOfStreamException.
           Завершать ли программу, решает вызывающий код (Main), а не этот класс. */
        private static string ReadLine(string prompt)
        {
            Console.Write(prompt);

            return Console.ReadLine() ?? throw new EndOfStreamException("Поток ввода закрыт.");
        }
    }
}
