using Calatro.Models;
using Calatro.Models.Interfaces;

namespace Calatro.Services;

public class HandEvaluator : IHandEvaluator
{
    private static readonly Dictionary<HandType, int> Multipliers = new()
    {
        { HandType.HighCard, 1 },
        { HandType.OnePair, 2 },
        { HandType.TwoPair, 2 },
        { HandType.ThreeOfAKind, 3 },
        { HandType.Straight, 4 },
        { HandType.Flush, 4 },
        { HandType.FullHouse, 4 },
        { HandType.FourOfAKind, 7 },
        { HandType.StraightFlush, 8 },
        { HandType.RoyalFlush, 8 }
    };

    private static readonly List<(Func<List<Card>, bool> condition, HandType type)> HandRanks = new()
    {
        (cards => IsFlush(cards) && IsStraight(cards) && cards.Max(c => c.Rank) == Rank.Ace, HandType.RoyalFlush),
        (cards => IsFlush(cards) && IsStraight(cards), HandType.StraightFlush),
        (cards => TopGroupCount(cards) == 4, HandType.FourOfAKind),
        (cards => TopGroupCount(cards) == 3 && SecondGroupCount(cards) == 2, HandType.FullHouse),
        (cards => IsFlush(cards), HandType.Flush),
        (cards => IsStraight(cards), HandType.Straight),
        (cards => TopGroupCount(cards) == 3, HandType.ThreeOfAKind),
        (cards => TopGroupCount(cards) == 2 && SecondGroupCount(cards) == 2, HandType.TwoPair),
        (cards => TopGroupCount(cards) == 2, HandType.OnePair),
    };

    public EvaluationResult Evaluate(List<Card> cards)
    {
        if (cards == null || cards.Count == 0)
            return new EvaluationResult(HandType.HighCard, 0, 1, 0);

        var type = HandRanks.FirstOrDefault(h => h.condition(cards)).type;
        
        if (type == 0) type = HandType.HighCard; 

        var sum = cards.Sum(c => (int)c.Rank);
        return new EvaluationResult(type, sum, Multipliers[type], sum * Multipliers[type]);
    }
    
    private static bool IsFlush(List<Card> cards) =>
        cards.Count == 5 && cards.Select(c => c.Suit).Distinct().Count() == 1; 

    private static bool IsStraight(List<Card> cards)
    {
        if (cards.Count != 5) return false; 
        var ranks = cards.Select(c => (int)c.Rank).OrderBy(r => r).ToList();
        return ranks.Last() - ranks.First() == 4 && ranks.Distinct().Count() == 5;
    }

    private static IEnumerable<IGrouping<Rank, Card>> Groups(List<Card> cards) =>
        cards.GroupBy(c => c.Rank).OrderByDescending(g => g.Count());

    private static int TopGroupCount(List<Card> cards) 
    {
        if (cards.Count == 0) return 0;
        return Groups(cards).First().Count();
    }

    private static int SecondGroupCount(List<Card> cards) 
    {
        var groups = Groups(cards).ToList();
        return groups.Count > 1 ? groups[1].Count() : 0; 
    }
}