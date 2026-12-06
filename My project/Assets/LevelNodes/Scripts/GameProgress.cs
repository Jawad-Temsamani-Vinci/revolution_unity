using UnityEngine;

// La progression du joueur : quel niveau est débloqué, lequel est terminé.
// PlayerPrefs enregistre les valeurs sur le disque : elles restent quand on relance le jeu.
public static class GameProgress
{
    public const int LevelCount = 3;

    // Le plus grand niveau débloqué (1 au début)
    public static int UnlockedLevel => PlayerPrefs.GetInt("UnlockedLevel", 1);

    public static bool IsUnlocked(int level)
    {
        return level <= UnlockedLevel;
    }

    public static bool IsCompleted(int level)
    {
        // Le dernier niveau ne débloque rien : on retient à part s'il est terminé
        if (level == LevelCount) return PlayerPrefs.GetInt("Level3Completed", 0) == 1;
        return level < UnlockedLevel;
    }

    public static void CompleteLevel(int level)
    {
        if (level == LevelCount) PlayerPrefs.SetInt("Level3Completed", 1);
        else if (level + 1 > UnlockedLevel) PlayerPrefs.SetInt("UnlockedLevel", level + 1);
        PlayerPrefs.Save();
    }

    public static void ResetProgress()
    {
        PlayerPrefs.SetInt("UnlockedLevel", 1);
        PlayerPrefs.SetInt("Level3Completed", 0);
        PlayerPrefs.Save();
    }
}
