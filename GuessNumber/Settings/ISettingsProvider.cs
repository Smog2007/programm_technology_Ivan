namespace GuessNumber.Settings;

public interface ISettingsProvider
{
    GameSettings Load();
    void Save(GameSettings settings);
}