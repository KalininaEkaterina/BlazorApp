namespace BlazorApp.Shared.Models;

public enum Suit
{
    Hearts,
    Diamonds,
    Clubs,
    Spades
}

public enum Rank
{
    Two = 2,
    Three = 3,
    Four = 4,
    Five = 5,
    Six = 6,
    Seven = 7,
    Eight = 8,
    Nine = 9,
    Ten = 10,
    Jack = 11,
    Queen = 12,
    King = 13,
    Ace = 14
}

public record Card(Suit Suit, Rank Rank)
{
    public int Value => Rank switch
    {
        Rank.Ace => 11,
        Rank.King or Rank.Queen or Rank.Jack => 10,
        _ => (int)Rank
    };

    public string Display => $"{GetRankSymbol()}{GetSuitSymbol()}";

    private string GetRankSymbol() => Rank switch
    {
        Rank.Ace => "A",
        Rank.King => "K",
        Rank.Queen => "Q",
        Rank.Jack => "J",
        _ => ((int)Rank).ToString()
    };

    private string GetSuitSymbol() => Suit switch
    {
        Suit.Hearts => "♥",
        Suit.Diamonds => "♦",
        Suit.Clubs => "♣",
        Suit.Spades => "♠",
        _ => ""
    };

    public bool IsRed => Suit is Suit.Hearts or Suit.Diamonds;
}
