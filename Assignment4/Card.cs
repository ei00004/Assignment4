using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;

namespace Assignment4
{
    public enum Suit
    {
        Clubs,
        Diamonds,
        Hearts,
        Spades
    }

    public enum Rank
    {
        Ace = 1,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        Ten,
        Jack,
        Queen,
        King
    }

    public class Card
    {
        public Suit Suit { get; set; }
        public Rank Rank { get; set; }

        public int Value
        {
            get
            {
                if (Rank == Rank.Ace)
                {
                    return 11;
                }

                if (Rank == Rank.Jack || Rank == Rank.Queen || Rank == Rank.King)
                {
                    return 10;
                }
                return (int)Rank;
            }
        }

        public string Name
        {
            get
            {
                return $"{Rank} of {Suit}";
            }
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
