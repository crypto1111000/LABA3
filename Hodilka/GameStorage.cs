using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace Hodilka
{
    // Сохранение партии в JSON-файл и загрузка из него (сериализация и десериализация).
    public static class GameStorage
    {
        /* Настройки сериализатора: отступы - чтобы файл было удобно читать,
           кириллица пишется как есть, а не кодами вида П. */
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
        };

        // Записывает партию в файл (файл перезаписывается).
        public static void Save(Game game, string path)
        {
            File.WriteAllText(path, JsonSerializer.Serialize(game, Options));
        }

        /* Читает партию из файла. Если файл испорчен (не JSON или недопустимые значения),
           выбрасывает InvalidDataException - вызывающему коду достаточно ловить одно исключение. */
        public static Game Load(string path)
        {
            string json = File.ReadAllText(path);

            try
            {
                return JsonSerializer.Deserialize<Game>(json, Options)
                    ?? throw new InvalidDataException("Файл сохранения пуст.");
            }
            catch (Exception ex) when (ex is JsonException || ex is ArgumentException)
            {
                throw new InvalidDataException("Файл сохранения повреждён.", ex);
            }
        }
    }
}
