using BlazorApp.Shared.Hubs;
using BlazorApp.Shared.Models;
using Microsoft.AspNetCore.SignalR.Client;

namespace BlazorApp.Client.Services;

public class BlackjackService : IAsyncDisposable
{
    private HubConnection? _hubConnection;
    private readonly string _hubUrl;

    public event Action<GameState>? OnGameStateUpdated;
    public event Action<string>? OnGameCreated;
    public event Action<string, string>? OnGameJoined;
    public event Action<string, string>? OnPlayerLeft;
    public event Action<string>? OnGameError;
    public event Action<string>? OnGameMessage;

    public string? CurrentGameId { get; private set; }
    public string? ConnectionId => _hubConnection?.ConnectionId;
    public bool IsConnected => _hubConnection?.State == HubConnectionState.Connected;

    public BlackjackService(IConfiguration configuration)
    {
        var baseUrl = configuration["BaseUrl"] ?? "";
        _hubUrl = $"{baseUrl}/blackjackhub";
    }

    public async Task ConnectAsync(string baseUrl)
    {
        if (_hubConnection != null)
        {
            await _hubConnection.DisposeAsync();
        }

        _hubConnection = new HubConnectionBuilder()
            .WithUrl($"{baseUrl}/blackjackhub")
            .WithAutomaticReconnect()
            .Build();

        RegisterHandlers();

        await _hubConnection.StartAsync();
    }

    private void RegisterHandlers()
    {
        if (_hubConnection == null) return;

        _hubConnection.On<string>(nameof(IBlackjackHubClient.GameCreated), gameId =>
        {
            CurrentGameId = gameId;
            OnGameCreated?.Invoke(gameId);
        });

        _hubConnection.On<string, string>(nameof(IBlackjackHubClient.GameJoined), (gameId, playerName) =>
        {
            CurrentGameId = gameId;
            OnGameJoined?.Invoke(gameId, playerName);
        });

        _hubConnection.On<string, string>(nameof(IBlackjackHubClient.PlayerLeft), (playerId, playerName) =>
        {
            OnPlayerLeft?.Invoke(playerId, playerName);
        });

        _hubConnection.On<GameState>(nameof(IBlackjackHubClient.GameStateUpdated), gameState =>
        {
            OnGameStateUpdated?.Invoke(gameState);
        });

        _hubConnection.On<string>(nameof(IBlackjackHubClient.GameError), message =>
        {
            OnGameError?.Invoke(message);
        });

        _hubConnection.On<string>(nameof(IBlackjackHubClient.GameMessage), message =>
        {
            OnGameMessage?.Invoke(message);
        });
    }

    public async Task CreateGameAsync(string playerName)
    {
        if (_hubConnection == null) return;
        await _hubConnection.InvokeAsync(nameof(IBlackjackHubServer.CreateGame), playerName);
    }

    public async Task JoinGameAsync(string gameId, string playerName)
    {
        if (_hubConnection == null) return;
        await _hubConnection.InvokeAsync(nameof(IBlackjackHubServer.JoinGame), gameId, playerName);
    }

    public async Task LeaveGameAsync()
    {
        if (_hubConnection == null || CurrentGameId == null) return;
        await _hubConnection.InvokeAsync(nameof(IBlackjackHubServer.LeaveGame), CurrentGameId);
        CurrentGameId = null;
    }

    public async Task StartGameAsync()
    {
        if (_hubConnection == null || CurrentGameId == null) return;
        await _hubConnection.InvokeAsync(nameof(IBlackjackHubServer.StartGame), CurrentGameId);
    }

    public async Task HitAsync()
    {
        if (_hubConnection == null || CurrentGameId == null) return;
        await _hubConnection.InvokeAsync(nameof(IBlackjackHubServer.Hit), CurrentGameId);
    }

    public async Task StandAsync()
    {
        if (_hubConnection == null || CurrentGameId == null) return;
        await _hubConnection.InvokeAsync(nameof(IBlackjackHubServer.Stand), CurrentGameId);
    }

    public async Task NewRoundAsync()
    {
        if (_hubConnection == null || CurrentGameId == null) return;
        await _hubConnection.InvokeAsync(nameof(IBlackjackHubServer.NewRound), CurrentGameId);
    }

    public async ValueTask DisposeAsync()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.DisposeAsync();
        }
    }
}
