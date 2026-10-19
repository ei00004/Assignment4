using System.Text;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using System.Security.Policy;
using System.ComponentModel;
using System.Net.Security;

namespace Assignment4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {

        private readonly Random random = new Random();
        private int playerScore;
        private int dealerScore;
        private DeckInspector deckInspector;

        public ObservableCollection<Card> Deck { get; } = new ObservableCollection<Card>();
        public ObservableCollection<Card> PlayerHand { get; } = new ObservableCollection<Card>();
        public ObservableCollection<Card> DealerHand { get; } = new ObservableCollection<Card>();

        public int PlayerScore
        {
            get => playerScore;
            set
            {
                if (playerScore != value)
                {
                    playerScore = value;
                    OnPropertyChanged(nameof(PlayerScore));
                }
            }
        }

        public int DealerScore
        {
            get => dealerScore;
            set
            {
                if (dealerScore != value)
                {
                    dealerScore = value;
                    OnPropertyChanged(nameof(DealerScore));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private MediaPlayer _mediaPlayer = new MediaPlayer();
        private bool isPlaying;
        string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "music", "Luigis Casino - New Super Mario Bros..mp3");

        public MainWindow()
        {
            InitializeComponent();

            _mediaPlayer.MediaEnded += MediaPlayer_MediaEnded;

            _mediaPlayer.Open(new Uri(filePath, UriKind.Absolute));
            _mediaPlayer.Play();
            btn_music.Content = "Stop Music";
            isPlaying = true;
            DataContext = this;
            StartNewGame();
        }

        private void StartNewGame()
        {
            CreateDeck();
            ShuffleDeck();

            PlayerHand.Clear();
            DealerHand.Clear();

            PlayerScore = 0;
            DealerScore = 0;

            DealPlayer();
            DealDealer();

            DealPlayer();
            DealDealer();

            UpdateScores();
        }

        private void CreateDeck()
        {
            Deck.Clear();

            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    Deck.Add(new Card
                    {
                        Suit = suit,
                        Rank = rank
                    });
                }
            }
        }

        private void ShuffleDeck()
        {
            for (int i = Deck.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                Card temp = Deck[i];
                Deck[i] = Deck[j];
                Deck[j] = temp;
            }
        }

        private void DealPlayer()
        {
            if (Deck.Count == 0)
                return;

            Card card = Deck[0];

            Deck.RemoveAt(0);
            PlayerHand.Add(card);
        }

        private void DealDealer()
        {
            if (Deck.Count == 0)
                return;

            Card card = Deck[0];

            Deck.RemoveAt(0);
            DealerHand.Add(card);
        }

        private void UpdateScores()
        {
            PlayerScore = CalculateScore(PlayerHand);
            DealerScore = CalculateScore(DealerHand);
        }

        private int CalculateScore(ObservableCollection<Card> hand)
        {
            int score = 0;
            int aceCount = 0;

            foreach (Card card in hand)
            {
                score += card.Value;

                if (card.Rank == Rank.Ace)
                {
                    aceCount++;
                }
            }
            while (score > 21 && aceCount > 0)
            {
                score -= 10;
                aceCount--;
            }
            return score;
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }

        private void HitButton_Click(object sender, RoutedEventArgs e)
        {
            if (Deck.Count == 0)
            {
                MessageBox.Show("There are no more cards in the deck.", "Deck Empty", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DealPlayer();
            UpdateScores();

            if (PlayerScore > 21)
            {
                MessageBox.Show("Bust! Your score is over 21");
            }
        }

        private void DeckButton_Click(object sender, RoutedEventArgs e)
        {
            if (deckInspector == null)
            {
                deckInspector = new DeckInspector(Deck);

                DeckInspector window = deckInspector;

                window.Closed += (closedSender, args) =>
                {
                    if (ReferenceEquals(deckInspector, window))
                    {
                        deckInspector = null;
                    }
                };
                window.Show();
            }
            else
            {
                if (!deckInspector.IsVisible)
                {
                    deckInspector.Show();
                }

                if (deckInspector.WindowState == WindowState.Minimized)
                {
                    deckInspector.WindowState = WindowState.Normal;
                }
                deckInspector.Activate();
            }
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void btn_music_Click(object sender, RoutedEventArgs e)
        {
            if (isPlaying == true)
            {
                _mediaPlayer.Stop();
                btn_music.Content = "Play Music";
                isPlaying = false;
            }
            else if (isPlaying == false)
            {
                _mediaPlayer.Play();
                btn_music.Content = "Stop Music";
                isPlaying = true;
            }
        }

        private void MediaPlayer_MediaEnded(object sender, EventArgs e)
        {
            _mediaPlayer.Position = TimeSpan.Zero;
            _mediaPlayer.Play();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _mediaPlayer.Close();
        }
    }
}