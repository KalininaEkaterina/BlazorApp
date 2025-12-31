using BlazorApp.Shared.Models;

namespace BlazorApp.Shared.Hubs;

public interface IBlackjackHubServer
{
    Task CreateGame(string playerName);
    Task JoinGame(string gameId, string playerName);
    Task LeaveGame(string gameId);
    Task StartGame(string gameId);
    Task Hit(string gameId);
    Task Stand(string gameId);
    Task NewRound(string gameId);
}

public interface IBlackjackHubClient
{
    Task GameCreated(string gameId);
    Task GameJoined(string gameId, string playerName);
    Task PlayerLeft(string playerId, string playerName);
    Task GameStateUpdated(GameState gameState);
    Task GameError(string message);
    Task GameMessage(string message);
}
