using Calatro.Models.Interfaces;

namespace Calatro.Models;

public class Hand : IHand
{
    private List<Card> cards = new();

    public IReadOnlyList<Card> Cards => cards;

    public void AddCard(Card card)
    {
        cards.Add(card);
    }

    public List<Card> Discard(List<int> indices)
    {
        var discarded = indices
            .OrderByDescending(i => i)
            .Select(i => cards[i])
            .ToList();

        foreach (var i in indices.OrderByDescending(i => i))
            cards.RemoveAt(i);

        return discarded;
    }

    public void SortBySuit()
    {
        cards = cards.OrderBy(c => c.Suit).ThenBy(c => c.Rank).ToList();
    }

    public void SortByRank()
    {
        cards = cards.OrderBy(c => c.Rank).ThenBy(c => c.Suit).ToList();
    }
    
    public void Clear()
    {
        cards.Clear();
    }
}