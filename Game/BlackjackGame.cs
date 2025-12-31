using BlazorApp.Shared.Models;

namespace BlazorApp.Game;

public class BlackjackGame
{
    private readonly string _gameId;
    private readonly List<Card> _deck = new();
    private readonly Dictionary<string, PlayerInfo> _players = new();
    private readonly List<Card> _dealerHand = new();
    private readonly Random _random = new();
    
    private GameStatus _status = GameStatus.WaitingForPlayers;
    private string? _currentPlayerId;
    private bool _dealerRevealed;

    public string GameId => _gameId;

    public BlackjackGame(string gameId)
    {
        _gameId = gameId;
    }

    public bool CanJoin => _status == GameStatus.WaitingForPlayers || _status == GameStatus.Finished;

    public void AddPlayer(string playerId, string playerName)
    {
        if (!CanJoin)
            throw new InvalidOperationException("Cannot join game in progress. Wait for the current round to finish.");

        _players[playerId] = new PlayerInfo(playerId, playerName);
    }

    public void RemovePlayer(string playerId)
    {
        _players.Remove(playerId);
    }

    public bool HasPlayer(string playerId) => _players.ContainsKey(playerId);

    public int PlayerCount => _players.Count;

    public void StartGame()
    {
        if (_players.Count == 0)
            throw new InvalidOperationException("Need at least one player to start");

        InitializeDeck();
        ShuffleDeck();
        DealInitialCards();
        
        _status = GameStatus.PlayerTurn;
        _currentPlayerId = _players.Keys.First();
        _dealerRevealed = false;

        CheckForBlackjacks();
    }

    public void PlayerHit(string playerId)
    {
        if (_status != GameStatus.PlayerTurn || _currentPlayerId != playerId)
            throw new InvalidOperationException("Not your turn");

        var player = _players[playerId];
        player.Hand.Add(DrawCard());

        if (CalculateHandValue(player.Hand) > 21)
        {
            player.HasBusted = true;
            MoveToNextPlayer();
        }
    }

    public void PlayerStand(string playerId)
    {
        if (_status != GameStatus.PlayerTurn || _currentPlayerId != playerId)
            throw new InvalidOperationException("Not your turn");

        _players[playerId].HasStood = true;
        MoveToNextPlayer();
    }

    public void NewRound()
    {
        foreach (var player in _players.Values)
        {
            player.Hand.Clear();
            player.HasBusted = false;
            player.HasStood = false;
            player.Result = PlayerResult.None;
        }

        _dealerHand.Clear();
        _dealerRevealed = false;
        _status = GameStatus.WaitingForPlayers;
    }

    public GameState GetGameState()
    {
        var dealerValue = _dealerRevealed 
            ? CalculateHandValue(_dealerHand) 
            : (_dealerHand.Count > 0 ? CalculateHandValue([_dealerHand[0]]) : 0);

        var visibleDealerHand = _dealerRevealed 
            ? _dealerHand.ToList() 
            : (_dealerHand.Count > 0 ? [_dealerHand[0]] : new List<Card>());

        var dealerState = new DealerState(
            visibleDealerHand,
            dealerValue,
            _dealerRevealed && CalculateHandValue(_dealerHand) > 21,
            _dealerRevealed
        );

        var playerStates = _players.Values.Select(p => new PlayerState(
            p.PlayerId,
            p.PlayerName,
            p.Hand.ToList(),
            CalculateHandValue(p.Hand),
            p.HasBusted,
            p.HasStood,
            p.Result
        )).ToList();

        var winnerMessage = _status == GameStatus.Finished 
            ? GenerateWinnerMessage() 
            : null;

        return new GameState(
            _gameId,
            _status,
            dealerState,
            playerStates,
            _currentPlayerId,
            winnerMessage
        );
    }

    private void InitializeDeck()
    {
        _deck.Clear();
        foreach (Suit suit in Enum.GetValues<Suit>())
        {
            foreach (Rank rank in Enum.GetValues<Rank>())
            {
                _deck.Add(new Card(suit, rank));
            }
        }
    }

    private void ShuffleDeck()
    {
        for (int i = _deck.Count - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (_deck[i], _deck[j]) = (_deck[j], _deck[i]);
        }
    }

    private Card DrawCard()
    {
        if (_deck.Count == 0)
        {
            InitializeDeck();
            ShuffleDeck();
        }

        var card = _deck[^1];
        _deck.RemoveAt(_deck.Count - 1);
        return card;
    }

    private void DealInitialCards()
    {
        for (int i = 0; i < 2; i++)
        {
            foreach (var player in _players.Values)
            {
                player.Hand.Add(DrawCard());
            }
            _dealerHand.Add(DrawCard());
        }
    }

    private void CheckForBlackjacks()
    {
        foreach (var player in _players.Values)
        {
            if (CalculateHandValue(player.Hand) == 21 && player.Hand.Count == 2)
            {
                player.HasStood = true;
            }
        }

        if (_players.Values.All(p => p.HasStood))
        {
            PlayDealerHand();
        }
    }

    private void MoveToNextPlayer()
    {
        var playerIds = _players.Keys.ToList();
        var currentIndex = playerIds.IndexOf(_currentPlayerId!);
        
        for (int i = currentIndex + 1; i < playerIds.Count; i++)
        {
            var nextPlayer = _players[playerIds[i]];
            if (!nextPlayer.HasBusted && !nextPlayer.HasStood)
            {
                _currentPlayerId = playerIds[i];
                return;
            }
        }

        PlayDealerHand();
    }

    private void PlayDealerHand()
    {
        _status = GameStatus.DealerTurn;
        _currentPlayerId = null;
        _dealerRevealed = true;

        var allPlayersBusted = _players.Values.All(p => p.HasBusted);
        
        if (!allPlayersBusted)
        {
            while (CalculateHandValue(_dealerHand) < 17)
            {
                _dealerHand.Add(DrawCard());
            }
        }

        DetermineWinners();
        _status = GameStatus.Finished;
    }

    private void DetermineWinners()
    {
        var dealerValue = CalculateHandValue(_dealerHand);
        var dealerBusted = dealerValue > 21;
        var dealerBlackjack = dealerValue == 21 && _dealerHand.Count == 2;

        foreach (var player in _players.Values)
        {
            var playerValue = CalculateHandValue(player.Hand);
            var playerBlackjack = playerValue == 21 && player.Hand.Count == 2;

            if (player.HasBusted)
            {
                player.Result = PlayerResult.Lose;
            }
            else if (playerBlackjack && !dealerBlackjack)
            {
                player.Result = PlayerResult.Blackjack;
            }
            else if (dealerBusted)
            {
                player.Result = PlayerResult.Win;
            }
            else if (playerValue > dealerValue)
            {
                player.Result = PlayerResult.Win;
            }
            else if (playerValue < dealerValue)
            {
                player.Result = PlayerResult.Lose;
            }
            else
            {
                player.Result = dealerBlackjack && !playerBlackjack 
                    ? PlayerResult.Lose 
                    : PlayerResult.Push;
            }
        }
    }

    private string GenerateWinnerMessage()
    {
        var results = _players.Values.Select(p => 
            $"{p.PlayerName}: {p.Result}").ToList();
        return string.Join(", ", results);
    }

    public static int CalculateHandValue(List<Card> hand)
    {
        int value = 0;
        int aces = 0;

        foreach (var card in hand)
        {
            if (card.Rank == Rank.Ace)
            {
                aces++;
                value += 11;
            }
            else
            {
                value += card.Value;
            }
        }

        while (value > 21 && aces > 0)
        {
            value -= 10;
            aces--;
        }

        return value;
    }

    private class PlayerInfo
    {
        public string PlayerId { get; }
        public string PlayerName { get; }
        public List<Card> Hand { get; } = new();
        public bool HasBusted { get; set; }
        public bool HasStood { get; set; }
        public PlayerResult Result { get; set; } = PlayerResult.None;

        public PlayerInfo(string playerId, string playerName)
        {
            PlayerId = playerId;
            PlayerName = playerName;
        }
    }
}
