using System;
using GuessNumber.Core;
using GuessNumber.Core.Difficulties;
using GuessNumber.IO;
using GuessNumber.Notifications;
using GuessNumber.Settings;
using GuessNumber.Statistics;

var settingsProvider = new FileSettingsProvider("settings.json");
var settings = settingsProvider.Load();

var output = new ConsoleOutput();
var input = new ConsoleInput();
var notifier = new GameNotifier();
var stats = new FileStatisticsStorage("statistics.json");

notifier.GuessMade += (_, e) =>
    Console.WriteLine($"[event] Попытка #{e.Attempt}: {e.Guess} → {e.Hint}");

notifier.GameFinished += (_, e) =>
    Console.WriteLine($"[event] Игра окончена: {(e.Won ? "победа" : "поражение")}, " +
                      $"попыток: {e.Attempts}, время: {e.Duration.TotalSeconds:F1} с");

output.WriteLine("=== Игра «Угадай число» ===");

var difficulties = new IDifficulty[]
{
    new EasyDifficulty(),
    new MediumDifficulty(),
    new HardDifficulty()
};

output.WriteLine("Выберите уровень сложности:");
for (int i = 0; i < difficulties.Length; i++)
    output.WriteLine($"{i + 1}. {difficulties[i].Name} ({difficulties[i].Min}..{difficulties[i].Max})");

var choice = input.ReadInt("Ваш выбор: ", 1, difficulties.Length);
var difficulty = difficulties[choice - 1];

settings.Difficulty = difficulty.Name;
settingsProvider.Save(settings);

var game = new Game(
    new RandomNumberGenerator(),
    input,
    output,
    notifier,
    stats,
    difficulty,
    settings.PlayerName);

game.Run();

output.WriteLine("\n=== Статистика ===");
foreach (var r in stats.GetAll())
    output.WriteLine($"{r.PlayedAt:yyyy-MM-dd HH:mm} | {r.PlayerName} | {r.Difficulty} | " +
                     $"{(r.Won ? "победа" : "поражение")} | попыток: {r.Attempts}");