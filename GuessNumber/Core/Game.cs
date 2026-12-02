using System;
using System.Diagnostics;
using GuessNumber.IO;
using GuessNumber.Notifications;
using GuessNumber.Statistics;

namespace GuessNumber.Core;

public sealed class Game
{
    private readonly INumberGenerator _generator;
    private readonly IInput _input;
    private readonly IOutput _output;
    private readonly IGameNotifier _notifier;
    private readonly IStatisticsStorage _statistics;
    private readonly IDifficulty _difficulty;
    private readonly string _playerName;

    public Game(
        INumberGenerator generator,
        IInput input,
        IOutput output,
        IGameNotifier notifier,
        IStatisticsStorage statistics,
        IDifficulty difficulty,
        string playerName)
    {
        _generator = generator;
        _input = input;
        _output = output;
        _notifier = notifier;
        _statistics = statistics;
        _difficulty = difficulty;
        _playerName = playerName;
    }

    public void Run()
    {
        _output.WriteLine($"Уровень сложности: {_difficulty.Name} ({_difficulty.Min}..{_difficulty.Max}, " +
                          $"попыток: {_difficulty.MaxAttempts})");
        _output.WriteLine($"Игрок: {_playerName}");

        var target = _generator.Generate(_difficulty.Min, _difficulty.Max);
        var sw = Stopwatch.StartNew();
        var won = false;
        var attempt = 0;

        while (attempt < _difficulty.MaxAttempts)
        {
            attempt++;
            var guess = _input.ReadInt(
                $"Попытка {attempt}/{_difficulty.MaxAttempts}. Ваш вариант: ",
                _difficulty.Min, _difficulty.Max);

            var args = new GuessEventArgs(attempt, guess, target);
            _notifier.RaiseGuess(args);

            if (args.IsCorrect)
            {
                won = true;
                _output.WriteLine($"Поздравляем! Вы угадали за {attempt} попыток.");
                break;
            }

            _output.WriteLine($"Не угадали. Загаданное число {args.Hint}.");
        }

        sw.Stop();

        if (!won)
            _output.WriteLine($"Попытки закончились. Было загадано число {target}.");

        _notifier.RaiseGameFinished(new GameFinishedEventArgs(won, attempt, sw.Elapsed));

        _statistics.Add(new GameResult
        {
            PlayerName = _playerName,
            Difficulty = _difficulty.Name,
            Won = won,
            Attempts = attempt,
            Target = target,
            PlayedAt = DateTime.Now
        });
    }
}