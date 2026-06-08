namespace Calatro.Models.Interfaces;

public interface IGame
{
    int HandsLeft { get; }
    int DiscardsLeft { get; }
    int ScoreRequired { get; }
    int CurrentScore { get; }
    int Round { get; }
    IHand Hand { get; }
    int DeckCount { get; }
    void NextRound();
    
    void StartNewRound();
    EvaluationResult PlayHand(List<int> cardIndices);
    List<Card> DiscardCards(List<int> cardIndices);
    bool IsRoundWon { get; }
    bool IsGameOver { get; }
    EvaluationResult PreviewHand(List<int> cardIndices);
    
}