namespace Calatro.Models.Interfaces;

public interface IDeck

{
    int Count { get; }
    void Shuffle();
    void Reset();
    Card Draw();
}