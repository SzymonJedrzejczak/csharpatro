namespace Calatro.Models.Interfaces;

public interface IHand
{
    IReadOnlyList<Card> Cards { get; }
    void AddCard(Card card);
    List<Card> Discard(List<int> indices);
    void SortBySuit();
    void SortByRank();
    void Clear();
}