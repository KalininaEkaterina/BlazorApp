using System.Collections.Concurrent;

namespace BlazorApp.Game;

public class GameManager
{
    private readonly ConcurrentDictionary<string, BlackjackGame> _games = new();
    private readonly ConcurrentDictionary<string, string> _playerToGame = new();

    public BlackjackGame CreateGame(string playerId, string playerName)
    {
        var gameId = GenerateGameId();
        var game = new BlackjackGame(gameId);
        game.AddPlayer(playerId, playerName);
        
        _games[gameId] = game;
        _playerToGame[playerId] = gameId;
        
        return game;
    }

    public BlackjackGame? GetGame(string gameId)
    {
        _games.TryGetValue(gameId, out var game);
        return game;
    }

    public BlackjackGame JoinGame(string gameId, string playerId, string playerName)
    {
        if (!_games.TryGetValue(gameId, out var game))
            throw new InvalidOperationException("Game not found");

        game.AddPlayer(playerId, playerName);
        _playerToGame[playerId] = gameId;
        
        return game;
    }

    public void LeaveGame(string playerId)
    {
        if (_playerToGame.TryRemove(playerId, out var gameId))
        {
            if (_games.TryGetValue(gameId, out var game))
            {
                game.RemovePlayer(playerId);
                
                if (game.PlayerCount == 0)
                {
                    _games.TryRemove(gameId, out _);
                }
            }
        }
    }

    public string? GetPlayerGameId(string playerId)
    {
        _playerToGame.TryGetValue(playerId, out var gameId);
        return gameId;
    }

    private static string GenerateGameId()
    {
        return Guid.NewGuid().ToString("N")[..8].ToUpper();
    }
}
