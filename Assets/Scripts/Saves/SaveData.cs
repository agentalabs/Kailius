using UnityEngine;

// Central PlayerPrefs facade. Every write flushes immediately: without an
// explicit Save, Android process death loses anything written since the
// last clean quit.
public static class SaveData
{
    public const string ScoreKey = "Score";
    public const string ScoreCoinsKey = "ScoreCoins";
    public const string ScoreGemsKey = "ScoreGems";
    public const string ScoreStarsKey = "ScoreStars";
    public const string AttackDamageKey = "AttackDamage";
    public const string DefenseKey = "Defense";
    public const string AudioVolumeKey = "AudioVolume";

    public static int GetInt(string key, int fallback = 0)
    {
        return PlayerPrefs.GetInt(key, fallback);
    }

    public static void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();
    }

    public static float GetFloat(string key, float fallback = 0f)
    {
        return PlayerPrefs.GetFloat(key, fallback);
    }

    public static void SetFloat(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(ScoreKey);
        PlayerPrefs.DeleteKey(ScoreCoinsKey);
        PlayerPrefs.DeleteKey(ScoreGemsKey);
        PlayerPrefs.DeleteKey(ScoreStarsKey);
        PlayerPrefs.DeleteKey(AttackDamageKey);
        PlayerPrefs.DeleteKey(DefenseKey);
        PlayerPrefs.Save();
    }
}
