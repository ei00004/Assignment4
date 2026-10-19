using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Assignment4
{
    /// <summary>
    /// Interaction logic for DeckInspector.xaml
    /// </summary>
    public partial class DeckInspector : Window, INotifyPropertyChanged
    {
        public ObservableCollection<Card> Deck { get; }
        private Card selectedCard;

        public Card SelectedCard
        {
            get => selectedCard;
            set
            {
                if (selectedCard != value)
                {
                    selectedCard = value;
                    OnPropertyChanged(nameof(SelectedCard));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public DeckInspector(ObservableCollection<Card> deck)
        {
            InitializeComponent();

            Deck = deck;
            DataContext = this;
        }

        private void MoveUpButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedCard == null)
                return;

            int index = Deck.IndexOf(SelectedCard);

            if (index <= 0)
                return;

            Deck.Move(index, index - 1);
        }

        private void MoveDownButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedCard == null)
                return;

            int index = Deck.IndexOf(SelectedCard);

            if (index < 0 || index >= Deck.Count - 1)
                return;

            Deck.Move(index, index + 1);
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
