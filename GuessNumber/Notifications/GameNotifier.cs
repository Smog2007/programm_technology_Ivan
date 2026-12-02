using System;
using GuessNumber.Core;

namespace GuessNumber.Notifications;

public sealed class GameNotifier : IGameNotifier
{
    public event EventHandler<GuessEventArgs>? GuessMade;
    public event EventHandler<GameFinishedEventArgs>? GameFinished;

    public void RaiseGuess(GuessEventArgs args) => GuessMade?.Invoke(this, args);
    public void RaiseGameFinished(GameFinishedEventArgs args) => GameFinished?.Invoke(this, args);
}