using Calatro.Models;
using Calatro.Models.Interfaces;
using Calatro.Services;

namespace Calatro;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        IGame game = new Game(new Deck(), new Hand(), new HandEvaluator());
        game.StartNewRound();

        Console.WriteLine("=== CALATRO ===");

        bool? sortedBySuit = null;
        while (!game.IsGameOver)
        {
            DisplayHand(game, sortedBySuit);
            DisplayStatus(game);

            Console.WriteLine("\n(G)raj | (O)drzuć | (S)ortuj po kolorze | Albo po (W)wartości");
            var input = Console.ReadLine()?.Trim().ToUpper();

            switch (input?[0])
            {
                case 'G':
                    try
                    {
                        var playIndices = GetIndices("Wybierz karty do zagrania (np. 0 1 2): ");
                        var preview = game.PreviewHand(playIndices);
                        Console.WriteLine(
                            $"\n► {preview.HandType} | {preview.Sum} x {preview.Multiplier} = {preview.Score} pkt");
                        Console.Write("Potwierdzasz? (T/N): ");
                        if (Console.ReadLine()?.Trim().ToUpper() == "T")
                        {
                            game.PlayHand(playIndices);
                            if (game.IsRoundWon) AdvanceRound(game);
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Błąd: {e.Message}");
                    }

                    break;

                case 'O':
                    try
                    {
                        var discardIndices = GetIndices("Wybierz karty do odrzucenia (np. 0 1 2): ");
                        game.DiscardCards(discardIndices);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Błąd: {e.Message}");
                    }

                    break;

                case 'S':
                    game.Hand.SortBySuit();
                    sortedBySuit = true;
                    break;

                case 'W':
                    game.Hand.SortByRank();
                    sortedBySuit = false;
                    break;
            }
        }

        Console.WriteLine("\n=== KONIEC GRY ===");
        Console.WriteLine($"Dotarłeś do rundy {game.Round}. Wynik: {game.CurrentScore}/{game.ScoreRequired}");
    }

    static void DisplayHand(IGame game, bool? sortedBySuit)
    {
        Console.WriteLine("\nTwoje karty:");
        if (sortedBySuit == null)
        {
            Console.WriteLine(string.Join("  ", game.Hand.Cards.Select((c, i) => $"[{i}]{c}")));
            return;
        }

        var groups = game.Hand.Cards
            .Select((card, idx) => (card, idx))
            .GroupBy(x => sortedBySuit.Value ? (object)x.card.Suit : x.card.Rank)
            .OrderBy(g => g.Key);

        foreach (var group in groups)
            Console.WriteLine(string.Join("  ", group.Select(x => $"[{x.idx}]{x.card}")));
    }

    static void DisplayStatus(IGame game)
    {
        Console.WriteLine(
            $"Runda: {game.Round} | Wynik: {game.CurrentScore}/{game.ScoreRequired} | Ręce: {game.HandsLeft} | Odrzucenia: {game.DiscardsLeft} | Karty w talii: {game.DeckCount}");
    }

    static void AdvanceRound(IGame game)
    {
        Console.WriteLine($"\n✓ Runda {game.Round} wygrana!");
        game.NextRound();
        game.StartNewRound();
        Console.WriteLine($"Runda {game.Round} — potrzebujesz {game.ScoreRequired} pkt");
    }

    static List<int> GetIndices(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Split(' ')
            .Where(s => int.TryParse(s, out _))
            .Select(int.Parse)
            .ToList() ?? new List<int>();
    }
}