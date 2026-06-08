using Calatro.Models.Interfaces;

namespace Calatro.Models;

public class Deck : IDeck
{
    private List<Card> cards;

    public Deck()
    {
        cards = new List<Card>();
        foreach (Suit suit in Enum.GetValues<Suit>())
        foreach (Rank rank in Enum.GetValues<Rank>())
            cards.Add(new Card(suit, rank));
    }

    public void Shuffle()
    {
        Random rng = new Random();
        cards = cards.OrderBy(_ => rng.Next()).ToList();
    }

    public Card Draw()
    {
        Card card = cards[0];
        cards.RemoveAt(0);
        return card;
    }
    
    public void Reset()
    {
        cards.Clear();
        foreach (Suit suit in Enum.GetValues<Suit>())
        foreach (Rank rank in Enum.GetValues<Rank>())
            cards.Add(new Card(suit, rank));
    }

    public int Count => cards.Count;
}