namespace Calatro.Models.Interfaces;

public interface IHandEvaluator
{
    EvaluationResult Evaluate(List<Card> cards);
}