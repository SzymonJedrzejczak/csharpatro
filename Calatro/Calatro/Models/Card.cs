namespace Calatro.Models;

public class Card
{
    public Suit Suit { get; }
    public Rank Rank { get; }
    
    public Card(Suit suit, Rank rank) { Suit = suit; Rank = rank; }
    
    public override string ToString()
    {
        string suitSymbol = Suit switch
        {
            Suit.Clubs => "♣",
            Suit.Diamonds => "♦",
            Suit.Hearts => "♥",
            Suit.Spades => "♠",
            _ => "?"
        };

        string rankSymbol = Rank switch
        {
            Rank.Jack => "J",
            Rank.Queen => "Q",
            Rank.King => "K",
            Rank.Ace => "A",
            _ => ((int)Rank).ToString()
        };

        return $"{rankSymbol}{suitSymbol}";
    }
    
}