using System.Text;

namespace Hodilka
{
    // Точка входа: консольная игра с сохранением незаконченной партии в файл.
    public static class Program
    {
        // Файл, в который сохраняется незаконченная партия.
        private const string SaveFilePath = "save.json";

        // Действия игрока в свой ход.
        private const int SaveAndExitAction = 0;
        private const int RollDiceAction = 1;

        public static void Main()
        {
            // Чтобы кириллица в консоли выводилась без искажений.
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                Run();
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine();
                Console.WriteLine("Ввод закрыт, программа завершена без сохранения.");
            }
        }

        /* Основной цикл: игроки по очереди бросают кубик, пока кто-то не доедет до финиша.
           Вместо броска можно сохранить партию и выйти - при следующем запуске она продолжится. */
        private static void Run()
        {
            Game game = LoadOrCreateGame();
            var dice = new Dice();
            // Что произошло на прошлом ходу: показывается под полем.
            string lastTurn = string.Empty;

            while (!game.IsOver)
            {
                ShowScreen(game, lastTurn);

                int action = ConsoleInput.ReadInt(
                    $"Ходит {game.CurrentPlayer.Name}. {RollDiceAction} - бросить кубик, {SaveAndExitAction} - сохранить и выйти: ",
                    SaveAndExitAction, RollDiceAction);

                if (action == SaveAndExitAction)
                {
                    GameStorage.Save(game, SaveFilePath);
                    Console.WriteLine($"Игра сохранена в файл {SaveFilePath}.");
                    return;
                }

                lastTurn = game.MakeTurn(dice);
            }

            ShowScreen(game, lastTurn);
            Console.WriteLine($"Победитель: {game.WinnerName}!");

            // Законченная партия больше не нужна: при следующем запуске начнётся новая.
            File.Delete(SaveFilePath);
        }

        // Если есть сохранение, предлагает продолжить его; иначе создаёт новую партию.
        private static Game LoadOrCreateGame()
        {
            if (File.Exists(SaveFilePath)
                && ConsoleInput.ReadBool("Найдена сохранённая игра. Продолжить? (1 - да, 0 - нет): "))
            {
                try
                {
                    return GameStorage.Load(SaveFilePath);
                }
                catch (InvalidDataException ex)
                {
                    Console.WriteLine($"{ex.Message} Начинается новая игра.");
                }
            }

            return CreateNewGame();
        }

        // Спрашивает число игроков и их имена, создаёт партию на стандартном поле.
        private static Game CreateNewGame()
        {
            int count = ConsoleInput.ReadInt(
                $"Количество игроков ({Game.MinPlayers}-{Game.MaxPlayers}): ", Game.MinPlayers, Game.MaxPlayers);

            var players = new List<Player>();

            for (int i = 1; i <= count; i++)
            {
                players.Add(new Player(ConsoleInput.ReadNonEmptyString($"Имя игрока {i}: ")));
            }

            return new Game(Board.CreateDefault(), players);
        }

        /* Перерисовывает экран: очищает консоль, рисует поле и пишет, что было на прошлом ходу.
           Если вывод перенаправлен в файл, Console.Clear() выбросил бы исключение - тогда не очищаем. */
        private static void ShowScreen(Game game, string lastTurn)
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }

            BoardView.Draw(game);
            Console.WriteLine(lastTurn);
        }
    }
}
