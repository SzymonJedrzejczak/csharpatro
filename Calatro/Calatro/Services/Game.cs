using Calatro.Models;
using Calatro.Models.Interfaces;

namespace Calatro.Services;

public class Game : IGame
{
    private readonly IDeck _deck;
    private readonly IHand _hand;
    private readonly IHandEvaluator _evaluator;

    private const int MaxHands = 5;
    private const int MaxDiscards = 4;
    private const int HandSize = 8;
    private const int BaseScoreRequired = 300;

    public int HandsLeft { get; private set; }
    public int DiscardsLeft { get; private set; }
    public int ScoreRequired { get; private set; }
    public int CurrentScore { get; private set; }
    public int Round { get; private set; }

    public bool IsRoundWon => CurrentScore >= ScoreRequired;
    public bool IsGameOver { get; private set; }

    public Game(IDeck deck, IHand hand, IHandEvaluator evaluator)
    {
        _deck = deck;
        _hand = hand;
        _evaluator = evaluator;
        Round = 1;
        ScoreRequired = BaseScoreRequired;
    }

    public void StartNewRound()
    {
        _hand.Clear();
        _deck.Reset();
        _deck.Shuffle();
        HandsLeft = MaxHands;
        DiscardsLeft = MaxDiscards;
        CurrentScore = 0;

        for (int i = 0; i < HandSize; i++)
            _hand.AddCard(_deck.Draw());
    }

    public EvaluationResult PlayHand(List<int> cardIndices)
    {
        if (HandsLeft == 0) throw new InvalidOperationException("Brak dostępnych rąk!");
        ValidateCardIndices(cardIndices);
        var selectedCards = cardIndices.Select(i => _hand.Cards[i]).ToList();
        var result = _evaluator.Evaluate(selectedCards);

        _hand.Discard(cardIndices);
        CurrentScore += result.Score;
        HandsLeft--;
        
        while (_hand.Cards.Count < HandSize && _deck.Count > 0)
            _hand.AddCard(_deck.Draw());
        
        if (!IsRoundWon && HandsLeft == 0)
            IsGameOver = true;

        return result;
    }
    
    public List<Card> DiscardCards(List<int> cardIndices)
    {
        if (DiscardsLeft == 0) throw new InvalidOperationException("Brak dostępnych odrzuceń!");
        ValidateCardIndices(cardIndices);
        var discarded = _hand.Discard(cardIndices);
        DiscardsLeft--;

        while (_hand.Cards.Count < HandSize && _deck.Count > 0)
            _hand.AddCard(_deck.Draw());

        return discarded;
    }
    
    public EvaluationResult PreviewHand(List<int> cardIndices)
    {
        ValidateCardIndices(cardIndices);
        var selectedCards = cardIndices.Select(i => _hand.Cards[i]).ToList();
        return _evaluator.Evaluate(selectedCards);
    }
    
    private void ValidateCardIndices(List<int> cardIndices)
    {
        if (cardIndices.Count is < 1 or > 5)
            throw new ArgumentException("Wybierz od 1 do 5 kart!");
        if (cardIndices.Distinct().Count() != cardIndices.Count)
            throw new ArgumentException("Nie możesz wybrać tej samej karty dwa razy!");
        if (cardIndices.Any(i => i < 0 || i >= _hand.Cards.Count))
            throw new ArgumentOutOfRangeException("Indeks karty poza zakresem!");
    }
    
    public IHand Hand => _hand;
    public int DeckCount => _deck.Count;

    public void NextRound()
    {
        Round++;
        ScoreRequired += 200;
    }
    
}
