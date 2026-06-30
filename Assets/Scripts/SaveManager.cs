using UnityEngine;

public static class SaveManager
{
    const string KeyUnlockedLevel = "UnlockedLevel";

    public static int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt(KeyUnlockedLevel, 1);
    }

    public static void SetUnlockedLevel(int level)
    {
        PlayerPrefs.SetInt(KeyUnlockedLevel, Mathf.Max(1, level));
        PlayerPrefs.Save();
    }
}
