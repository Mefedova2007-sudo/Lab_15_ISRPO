using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Clicker_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const int TotalPairs = 10;
        private readonly List<string> _originalEmojis = new List<string>()
            {
                "🐙","🐙","🐷","🐷",
                "🐗","🐗","🐔","🐔",
                "🦔","🦔","🐺","🐺",
                "🦊","🦊","🦈","🦈",
                "🐸","🐸","🐦","🐦",
            };
    
        DispatcherTimer _timer = new DispatcherTimer();
        int _tenthsOfSecondsElapsed;
        int matchesFound;
        private Random _random = new Random();
        TextBlock? _lastTextBlockClicked;
        bool _findingMatch = false;
        public MainWindow() {
            InitializeComponent();
            InitializeTimer();
            SetUpGame();
        }
        private void InitializeTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(.1);
            _timer.Tick += Timer_Tick;
        }
        private void Timer_Tick(object? sender, EventArgs e){
            _tenthsOfSecondsElapsed++;
            timeTextBlock.Text = $"{_tenthsOfSecondsElapsed / 10F:0.0s}";
            if (matchesFound == TotalPairs)
            {
                if (matchesFound == TotalPairs)
                {
                    _timer.Stop();
                    timeTextBlock.Text += " - Play again?";
                }
            }
        }



        private void AssignRandomEmojis()
        {

            var emojis = new List<string>(_originalEmojis);

            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBlock.Name != "timeTextBlock")
                {
                    textBlock.Visibility = Visibility.Visible;
                    int index = _random.Next(emojis.Count);
                    textBlock.Text = emojis[index];
                    emojis.RemoveAt(index);
                }
            }
        }
            private void SetUpGame()
        {
            AssignRandomEmojis();
            _timer.Start();
            _tenthsOfSecondsElapsed = 0;
            matchesFound = 0;
        }
  

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {  
            TextBlock textBlock = sender as TextBlock;
            if (_findingMatch == false)
            {
                textBlock.Visibility = Visibility.Hidden;
                _lastTextBlockClicked = textBlock;
                _findingMatch = true;
            }
            else if (textBlock.Text == _lastTextBlockClicked.Text)
            {
                matchesFound++;  //Добавьте эту строку, чтобы значение matchesFound увеличивалось с каждой успешно найденной парой.
            }
            else
            {
                _lastTextBlockClicked.Visibility = Visibility.Visible;
                _findingMatch = false;
            }

        }

        private void TimeTextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (matchesFound == 10)
            {
                SetUpGame();
            }
        }
    }
}
