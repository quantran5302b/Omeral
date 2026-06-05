using UnityEngine;

public static class LevelProgress
{
    private const string highestLevel = "HighestLevelUnlocked";

    private const string currentLevel = "CurrentLevel";


    public static int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt(highestLevel, 1);
    }
    public static int GetCurrentLevel()
    {
        return PlayerPrefs.GetInt(currentLevel, 1);
    }

    public static void UnlockLevel(int level)
    {
        int current = GetUnlockedLevel();
        if (level > current)
        {
            PlayerPrefs.SetInt(highestLevel, level);
            PlayerPrefs.Save();
        }
    }
    public static void SetCurrentLevel(int level)
    {
        PlayerPrefs.SetInt(currentLevel, level);
        PlayerPrefs.Save();
    }
}
