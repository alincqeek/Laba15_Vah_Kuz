
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;


namespace Laba15_Kuzvah_sharp;
public partial class MainWindow : Window
{
    private const int TotalPairs = 10;
    private readonly Random _random = new Random();
    TextBlock _lastTextBlockClicked;
    private bool _findingMatch = false;
    private readonly DispatcherTimer _timer = new DispatcherTimer();
    private int _tenthsOfSecondsElapsed;
    private int _matchesFound;
    private readonly List<string> _originalEmojis = new List<string>()
        {
            "💩","💩",
            "🤡","🤡",
            "💀","💀",
            "👾","👾",
            "🐔","🐔",
            "🐸","🐸",
            "🐷","🐷",
            "🐲","🐲",
            "🐹","🐹",
            "🦝","🦝"
        };

    public MainWindow()
    {
        InitializeComponent();
        InitializeTimer();
        SetUpGame();
    }
    private void InitializeTimer()
    {
        _timer.Interval = TimeSpan.FromSeconds(.1);
        _timer.Tick += Timer_Tick;
    }

    private void SetUpGame()
    {

        AssignRandomemojis();
        _timer.Start();
        _tenthsOfSecondsElapsed = 0;
        _matchesFound = 0;
    }

    private void AssignRandomemojis()
    {
        var emojis = new List<string>(_originalEmojis);
        foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
        {
            if (textBlock.Name != "timeTextBlock")
            {
                int index = _random.Next(_originalEmojis.Count);
                string nextEmoji = _originalEmojis[index];
                textBlock.Text = nextEmoji;
                _originalEmojis.RemoveAt(index);
            }
        }
    }
    private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (!(sender is TextBlock clickedTextBlock &&
            clickedTextBlock.Visibility == Visibility.Visible))
            return;
        if (!_findingMatch)
        {
            clickedTextBlock.Visibility = Visibility.Hidden;
            _lastTextBlockClicked = clickedTextBlock;
            _findingMatch = true;
            return;
        }
        if (clickedTextBlock == _lastTextBlockClicked)
            return;
        if (clickedTextBlock.Text == _lastTextBlockClicked.Text)
        {
            clickedTextBlock.Visibility = Visibility.Hidden;
            _matchesFound++;
        }
        else
        {
            _lastTextBlockClicked.Visibility = Visibility.Visible;
        }
        _findingMatch = false;
    }

    private void TimeTextBlock_MouseDown(object sender,
        MouseButtonEventArgs e)
    {
        if (_matchesFound == TotalPairs)
        {
            SetUpGame();
        }
    }
    private void Timer_Tick(object sender, EventArgs e)
    {
        _tenthsOfSecondsElapsed++;
        timeTextBlock.Text = $"{_tenthsOfSecondsElapsed / 10F:0.0s}";
        if (_matchesFound == TotalPairs)
        {
            _timer.Stop();
            timeTextBlock.Text += " -Play again?";
        }
    }
}