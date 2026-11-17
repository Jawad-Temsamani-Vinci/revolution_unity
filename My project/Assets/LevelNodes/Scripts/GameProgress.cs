using UnityEngine;

public static class GameProgress
{
    public const int LevelCount = 3;

    public static int UnlockedLevel => PlayerPrefs.GetInt("UnlockedLevel", 1);

    public static bool IsUnlocked(int level)
    {
        return level >= 1 && level <= LevelCount && level <= UnlockedLevel;
    }

    public static bool IsCompleted(int level)
    {
        if (level < 1 || level > LevelCount)
        {
            return false;
        }

        return level < UnlockedLevel ||
            (level == LevelCount && PlayerPrefs.GetInt("Level3Completed", 0) == 1);
    }

    public static void CompleteLevel(int level)
    {
        if (level < 1 || level > LevelCount || !IsUnlocked(level))
        {
            return;
        }

        int nextUnlockedLevel = Mathf.Min(LevelCount, level + 1);
        int currentUnlockedLevel = Mathf.Min(UnlockedLevel, LevelCount);
        PlayerPrefs.SetInt("UnlockedLevel", Mathf.Max(currentUnlockedLevel, nextUnlockedLevel));
        if (level == LevelCount)
        {
            PlayerPrefs.SetInt("Level3Completed", 1);
        }

        PlayerPrefs.Save();
    }

    public static void ResetProgress()
    {
        PlayerPrefs.SetInt("UnlockedLevel", 1);
        PlayerPrefs.SetInt("Level3Completed", 0);
        PlayerPrefs.Save();
    }
}
