using System.Windows;
using System.Windows.Controls;

namespace Hodilka.Wpf
{
    // Окно ввода имён игроков для новой партии. Пустые поля пропускаются.
    public partial class NewGameWindow : Window
    {
        // Ширина подписи «Игрок N:» слева от поля ввода.
        private const double LabelWidth = 70;

        private readonly List<TextBox> _nameBoxes = new List<TextBox>();

        public NewGameWindow()
        {
            InitializeComponent();

            HintText.Text = $"Введите имена игроков (от {Game.MinPlayers} до {Game.MaxPlayers}). Пустые поля не учитываются.";

            for (int i = 1; i <= Game.MaxPlayers; i++)
            {
                var nameBox = new TextBox { Width = 200 };
                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 5) };
                row.Children.Add(new TextBlock { Text = $"Игрок {i}:", Width = LabelWidth, VerticalAlignment = VerticalAlignment.Center });
                row.Children.Add(nameBox);

                NamesPanel.Children.Add(row);
                _nameBoxes.Add(nameBox);
            }

            Loaded += (sender, e) => _nameBoxes[0].Focus();
        }

        // Игроки, которых ввели в окне; заполняется при нажатии «Начать».
        public List<Player> Players { get; private set; } = new List<Player>();

        // Проверяет, что игроков достаточно, и закрывает окно с результатом true.
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            List<string> names = _nameBoxes
                .Select(box => box.Text.Trim())
                .Where(name => name.Length > 0)
                .ToList();

            if (names.Count < Game.MinPlayers)
            {
                MessageBox.Show($"Нужно не меньше {Game.MinPlayers} игроков.", Title, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Players = names.Select(name => new Player(name)).ToList();
            DialogResult = true;
        }
    }
}
