using BlazorApp.Game;
using BlazorApp.Shared.Hubs;
using BlazorApp.Shared.Models;
using Microsoft.AspNetCore.SignalR;

namespace BlazorApp.Hubs;

public class BlackjackHub : Hub<IBlackjackHubClient>, IBlackjackHubServer
{
    private readonly GameManager _gameManager;

    public BlackjackHub(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    public async Task CreateGame(string playerName)
    {
        try
        {
            var game = _gameManager.CreateGame(Context.ConnectionId, playerName);
            await Groups.AddToGroupAsync(Context.ConnectionId, game.GameId);
            await Clients.Caller.GameCreated(game.GameId);
            await Clients.Caller.GameStateUpdated(game.GetGameState());
        }
        catch (Exception ex)
        {
            await Clients.Caller.GameError(ex.Message);
        }
    }

    public async Task JoinGame(string gameId, string playerName)
    {
        try
        {
            var game = _gameManager.JoinGame(gameId, Context.ConnectionId, playerName);
            await Groups.AddToGroupAsync(Context.ConnectionId, gameId);
            await Clients.Group(gameId).GameJoined(gameId, playerName);
            await Clients.Group(gameId).GameStateUpdated(game.GetGameState());
        }
        catch (Exception ex)
        {
            await Clients.Caller.GameError(ex.Message);
        }
    }

    public async Task LeaveGame(string gameId)
    {
        try
        {
            var game = _gameManager.GetGame(gameId);
            _gameManager.LeaveGame(Context.ConnectionId);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, gameId);
            
            if (game != null && game.PlayerCount > 0)
            {
                await Clients.Group(gameId).PlayerLeft(Context.ConnectionId, "Player");
                await Clients.Group(gameId).GameStateUpdated(game.GetGameState());
            }
        }
        catch (Exception ex)
        {
            await Clients.Caller.GameError(ex.Message);
        }
    }

    public async Task StartGame(string gameId)
    {
        try
        {
            var game = _gameManager.GetGame(gameId) 
                ?? throw new InvalidOperationException("Game not found");
            
            game.StartGame();
            await Clients.Group(gameId).GameMessage("Game started! Good luck!");
            await Clients.Group(gameId).GameStateUpdated(game.GetGameState());
        }
        catch (Exception ex)
        {
            await Clients.Caller.GameError(ex.Message);
        }
    }

    public async Task Hit(string gameId)
    {
        try
        {
            var game = _gameManager.GetGame(gameId) 
                ?? throw new InvalidOperationException("Game not found");
            
            game.PlayerHit(Context.ConnectionId);
            await Clients.Group(gameId).GameStateUpdated(game.GetGameState());
        }
        catch (Exception ex)
        {
            await Clients.Caller.GameError(ex.Message);
        }
    }

    public async Task Stand(string gameId)
    {
        try
        {
            var game = _gameManager.GetGame(gameId) 
                ?? throw new InvalidOperationException("Game not found");
            
            game.PlayerStand(Context.ConnectionId);
            await Clients.Group(gameId).GameStateUpdated(game.GetGameState());
        }
        catch (Exception ex)
        {
            await Clients.Caller.GameError(ex.Message);
        }
    }

    public async Task NewRound(string gameId)
    {
        try
        {
            var game = _gameManager.GetGame(gameId) 
                ?? throw new InvalidOperationException("Game not found");
            
            game.NewRound();
            game.StartGame();
            await Clients.Group(gameId).GameMessage("New round started!");
            await Clients.Group(gameId).GameStateUpdated(game.GetGameState());
        }
        catch (Exception ex)
        {
            await Clients.Caller.GameError(ex.Message);
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var gameId = _gameManager.GetPlayerGameId(Context.ConnectionId);
        if (gameId != null)
        {
            await LeaveGame(gameId);
        }
        await base.OnDisconnectedAsync(exception);
    }
}
