namespace BlazorApp.Shared.Models;

public enum GameStatus
{
    WaitingForPlayers,
    InProgress,
    PlayerTurn,
    DealerTurn,
    Finished
}

public enum PlayerResult
{
    None,
    Win,
    Lose,
    Push,
    Blackjack
}

public record PlayerState(
    string PlayerId,
    string PlayerName,
    List<Card> Hand,
    int HandValue,
    bool HasBusted,
    bool HasStood,
    PlayerResult Result
);

public record DealerState(
    List<Card> Hand,
    int HandValue,
    bool HasBusted,
    bool RevealHoleCard
);

public record GameState(
    string GameId,
    GameStatus Status,
    DealerState Dealer,
    List<PlayerState> Players,
    string? CurrentPlayerId,
    string? WinnerMessage
);
