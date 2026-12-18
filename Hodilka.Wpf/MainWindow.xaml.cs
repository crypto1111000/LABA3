using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Hodilka.Wpf
{
    /* Главное окно: поле, список игроков, кнопки и журнал ходов.
       Правила игры здесь не повторяются - окно только вызывает методы Game и показывает результат. */
    public partial class MainWindow : Window
    {
        // Файл сохранения; формат тот же, что у консольной версии (GameStorage).
        private const string SaveFilePath = "save.json";

        private readonly IDice _dice = new Dice();

        // Текущая партия; null, пока игра не начата.
        private Game? _game;

        public MainWindow()
        {
            InitializeComponent();
        }

        // При открытии окна: продолжить сохранённую игру или начать новую. «Отмена» закрывает программу.
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Game? game = TryLoadSavedGame() ?? AskNewGame();

            if (game == null)
            {
                Close();
                return;
            }

            StartGame(game);
        }

        // При закрытии окна незаконченная партия сохраняется в файл - при следующем запуске её можно продолжить.
        private void Window_Closing(object? sender, CancelEventArgs e)
        {
            if (_game == null || _game.IsOver)
            {
                return;
            }

            try
            {
                GameStorage.Save(_game, SaveFilePath);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Не удалось сохранить игру: {ex.Message}", Title, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Ход текущего игрока: бросок кубика, перерисовка поля, запись в журнал.
        private void RollButton_Click(object sender, RoutedEventArgs e)
        {
            if (_game == null || _game.IsOver)
            {
                return;
            }

            AddToLog(_game.MakeTurn(_dice));
            Redraw();

            if (_game.IsOver)
            {
                // Законченная партия больше не нужна: при следующем запуске начнётся новая.
                File.Delete(SaveFilePath);
                MessageBox.Show($"Победитель: {_game.WinnerName}!", Title, MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Новая партия вместо текущей (текущая не сохраняется).
        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            Game? game = AskNewGame();

            if (game != null)
            {
                File.Delete(SaveFilePath);
                StartGame(game);
            }
        }

        // Если есть файл сохранения и игрок согласен, загружает из него партию; иначе возвращает null.
        private Game? TryLoadSavedGame()
        {
            if (!File.Exists(SaveFilePath))
            {
                return null;
            }

            MessageBoxResult answer = MessageBox.Show(
                "Найдена сохранённая игра. Продолжить её?", Title, MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
            {
                return null;
            }

            try
            {
                return GameStorage.Load(SaveFilePath);
            }
            catch (InvalidDataException ex)
            {
                MessageBox.Show($"{ex.Message} Начинается новая игра.", Title, MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
        }

        // Открывает окно ввода имён. Возвращает новую партию или null, если нажата «Отмена».
        private Game? AskNewGame()
        {
            var dialog = new NewGameWindow { Owner = this };

            return dialog.ShowDialog() == true
                ? new Game(Board.CreateDefault(), dialog.Players)
                : null;
        }

        // Делает партию текущей и показывает её с чистым журналом.
        private void StartGame(Game game)
        {
            _game = game;
            LogList.Items.Clear();
            Redraw();
        }

        // Перерисовывает поле, список игроков и надпись на кнопке броска.
        private void Redraw()
        {
            if (_game == null)
            {
                return;
            }

            BoardPainter.Draw(BoardGrid, _game);
            DrawPlayers(_game);

            RollButton.IsEnabled = !_game.IsOver;

            if (_game.IsOver)
            {
                RollButton.Content = $"Победил {_game.WinnerName}";
            }
            else if (_game.CurrentPlayer.SkipTurns > 0)
            {
                // Игрок стоит в пробке: нажатие кнопки не бросает кубик, а пропускает его ход.
                RollButton.Content = $"Пропуск хода ({_game.CurrentPlayer.Name})";
            }
            else
            {
                RollButton.Content = $"Бросить кубик ({_game.CurrentPlayer.Name})";
            }
        }

        // Список игроков: фишка, имя, клетка, пропуски. Тот, кто ходит, выделен жирным.
        private void DrawPlayers(Game game)
        {
            PlayersPanel.Children.Clear();

            for (int i = 0; i < game.Players.Count; i++)
            {
                Player player = game.Players[i];
                string skip = player.SkipTurns > 0 ? $", пропуск: {player.SkipTurns}" : string.Empty;
                bool isCurrent = !game.IsOver && i == game.CurrentPlayerIndex;

                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
                row.Children.Add(BoardPainter.CreateToken(i));
                row.Children.Add(new TextBlock
                {
                    Text = $" {player.Name}: клетка {player.Position}{skip}",
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = isCurrent ? FontWeights.Bold : FontWeights.Normal
                });

                PlayersPanel.Children.Add(row);
            }
        }

        // Добавляет сообщение о ходе в начало журнала.
        private void AddToLog(string text)
        {
            LogList.Items.Insert(0, new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap });
        }
    }
}
